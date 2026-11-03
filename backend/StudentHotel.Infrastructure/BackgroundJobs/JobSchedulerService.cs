using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Jobs;
using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Infrastructure.Database;
using StudentHotel.Shared.Options;

namespace StudentHotel.Infrastructure.BackgroundJobs;

/// <summary>
/// The scheduler (story #15). ASP.NET starts it together with the API (it is a hosted service)
/// and it runs until the API stops.
///
/// Every CheckIntervalSeconds (default 60) it looks at each job: if the job has not started since
/// its latest planned time (JobSchedule.IsDue), it starts it through the JobRunner.
/// The "has it run?" answer comes from the JobRuns table, not from memory, so it survives a restart:
/// if the API was off on the 1st at 01:00, the monthly charges are created as soon as it is back.
/// </summary>
public sealed class JobSchedulerService(
    IServiceScopeFactory scopeFactory,
    JobRunner jobRunner,
    TimeProvider clock,
    IOptions<BackgroundJobsOptions> options,
    ILogger<JobSchedulerService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
        {
            logger.LogInformation("Background job scheduler is disabled (BackgroundJobs:Enabled = false).");
            return;
        }

        try
        {
            await jobRunner.RecoverInterruptedRunsAsync(stoppingToken);

            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.CheckIntervalSeconds), clock);

            // First check right away, then on every tick
            do
            {
                await StartDueJobsAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The API is stopping - normal end
        }
    }

    private async Task StartDueJobsAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var jobs = scope.ServiceProvider.GetRequiredService<IEnumerable<IBackgroundJob>>();
            var localNow = clock.GetLocalNow().DateTime;

            foreach (var job in jobs)
            {
                if (jobRunner.IsRunning(job.Key))
                    continue;

                var lastStartedUtc = await db.JobRuns
                    .Where(x => x.JobKey == job.Key)
                    .MaxAsync(x => (DateTime?)x.StartedAtUtc, ct);

                DateTime? lastStartedLocal = lastStartedUtc is null
                    ? null
                    : TimeZoneInfo.ConvertTimeFromUtc(lastStartedUtc.Value, clock.LocalTimeZone);

                if (!job.Schedule.IsDue(localNow, lastStartedLocal))
                    continue;

                try
                {
                    await jobRunner.StartAsync(job.Key, JobTrigger.Schedule, null, ct);
                }
                catch (StudentHotelBusinessRuleException)
                {
                    // Started by "Run now" a moment ago - nothing to do
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // E.g. the database is not reachable for a moment. Log it and try again on the next tick;
            // the scheduler itself must not stop.
            logger.LogError(ex, "Background job scheduler check failed.");
        }
    }
}
