using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StudentHotel.Application.Abstractions;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Jobs;
using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Infrastructure.Database;

namespace StudentHotel.Infrastructure.BackgroundJobs;

/// <summary>
/// Runs background jobs and writes their history (story #15). Singleton: it lives as long as the
/// API, so it can remember which jobs are running right now.
///
/// A run, step by step:
/// 1. Mark the job as running (a second start of the same job gets "jobs.already_running").
/// 2. Save a JobRun row with Status = Running, and return its id to the caller at once.
/// 3. On a background thread, in a NEW DI scope (own DbContext, because the HTTP request that
///    pressed "Run now" may already be finished), run the job.
/// 4. Save Succeeded + the numbers, or Failed + the error message.
/// </summary>
public sealed class JobRunner(
    IServiceScopeFactory scopeFactory,
    TimeProvider clock,
    IHostApplicationLifetime lifetime,
    ILogger<JobRunner> logger) : IJobRunner
{
    private readonly HashSet<string> _running = new();
    private readonly object _lock = new();

    public bool IsRunning(string jobKey)
    {
        lock (_lock)
            return _running.Contains(jobKey);
    }

    public async Task<int> StartAsync(string jobKey, JobTrigger trigger, int? startedByUserId, CancellationToken ct)
    {
        await using (var scope = scopeFactory.CreateAsyncScope())
        {
            var jobs = scope.ServiceProvider.GetRequiredService<IEnumerable<IBackgroundJob>>();
            if (!jobs.Any(x => x.Key == jobKey))
                throw new StudentHotelNotFoundException($"Background job '{jobKey}' does not exist.");
        }

        lock (_lock)
        {
            if (!_running.Add(jobKey))
                throw new StudentHotelBusinessRuleException("jobs.already_running", "This job is already running.");
        }

        int runId;
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            var run = JobRunEntity.Start(jobKey, trigger, startedByUserId, clock.GetUtcNow().UtcDateTime);
            db.JobRuns.Add(run);
            await db.SaveChangesAsync(ct);
            runId = run.Id;
        }
        catch
        {
            MarkStopped(jobKey);
            throw;
        }

        // Not awaited on purpose: the caller gets the run id now, the job continues in the background.
        // ApplicationStopping cancels the job when the API shuts down.
        _ = Task.Run(() => ExecuteAsync(runId, jobKey, lifetime.ApplicationStopping));

        return runId;
    }

    private async Task ExecuteAsync(int runId, string jobKey, CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var job = scope.ServiceProvider.GetRequiredService<IEnumerable<IBackgroundJob>>().Single(x => x.Key == jobKey);

            logger.LogInformation("Background job {JobKey} started (run {RunId}).", jobKey, runId);

            JobResult? result = null;
            string? error = null;

            try
            {
                result = await job.RunAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                error = "Stopped because the API was shutting down.";
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Background job {JobKey} failed (run {RunId}).", jobKey, runId);
                error = ex.Message;
            }

            // Fresh scope for the result: the job's DbContext may hold half-saved changes after an error
            await using var resultScope = scopeFactory.CreateAsyncScope();
            var db = resultScope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var run = await db.JobRuns.SingleAsync(x => x.Id == runId, CancellationToken.None);
            var finishedAtUtc = clock.GetUtcNow().UtcDateTime;

            if (result is not null)
                run.Succeed(result.Processed, result.Skipped, result.Failed, finishedAtUtc);
            else
                run.Fail(error!, finishedAtUtc);

            await db.SaveChangesAsync(CancellationToken.None);

            logger.LogInformation("Background job {JobKey} ended with {Status} (run {RunId}).", jobKey, run.Status, runId);
        }
        catch (Exception ex)
        {
            // Only if even the result could not be saved (e.g. the database is down).
            // The row stays Running and is closed by RecoverInterruptedRunsAsync on the next start.
            logger.LogError(ex, "Could not save the result of background job {JobKey} (run {RunId}).", jobKey, runId);
        }
        finally
        {
            MarkStopped(jobKey);
        }
    }

    /// <summary>
    /// Called once when the API starts: a run that is still "Running" in the database cannot
    /// really be running (the API was stopped or crashed during it), so it is marked as failed.
    /// </summary>
    public async Task RecoverInterruptedRunsAsync(CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        var stuck = await db.JobRuns.Where(x => x.Status == JobRunStatus.Running).ToListAsync(ct);
        if (stuck.Count == 0)
            return;

        var nowUtc = clock.GetUtcNow().UtcDateTime;
        foreach (var run in stuck)
            run.Fail("Interrupted: the API stopped while the job was running.", nowUtc);

        await db.SaveChangesAsync(ct);
        logger.LogWarning("Marked {Count} interrupted background job run(s) as failed.", stuck.Count);
    }

    private void MarkStopped(string jobKey)
    {
        lock (_lock)
            _running.Remove(jobKey);
    }
}
