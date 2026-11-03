using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Jobs;
using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Infrastructure.BackgroundJobs;

namespace StudentHotel.Tests.JobTests.UnitTests;

/// <summary>
/// JobRunner with a real DI container and an in-memory database, but fake jobs,
/// so we can control whether a job succeeds, fails or keeps running.
/// </summary>
public class JobRunnerUnitTests : IAsyncDisposable
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero));
    private readonly FakeJob _job = new();
    private readonly ServiceProvider _services;
    private readonly JobRunner _runner;

    public JobRunnerUnitTests()
    {
        var dbName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(_clock);
        services.AddDbContext<DatabaseContext>(o => o.UseInMemoryDatabase(dbName));
        services.AddSingleton<IBackgroundJob>(_job);
        _services = services.BuildServiceProvider();

        _runner = new JobRunner(
            _services.GetRequiredService<IServiceScopeFactory>(),
            _clock,
            new FakeLifetime(),
            NullLogger<JobRunner>.Instance);
    }

    public ValueTask DisposeAsync() => _services.DisposeAsync();

    private async Task<JobRunEntity> WaitForEndAsync(int runId)
    {
        // The job runs on a background thread; wait (max 5 s) until the runner is done with it
        for (var i = 0; i < 500 && _runner.IsRunning(_job.Key); i++)
            await Task.Delay(10);

        using var scope = _services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<DatabaseContext>().JobRuns.SingleAsync(x => x.Id == runId);
    }

    [Fact]
    public async Task StartAsync_JobSucceeds_SavesNumbers()
    {
        _job.Result = new JobResult(Processed: 12, Skipped: 3);

        var runId = await _runner.StartAsync(_job.Key, JobTrigger.Manual, startedByUserId: 1, CancellationToken.None);
        _job.Finish();
        var run = await WaitForEndAsync(runId);

        Assert.Equal(JobRunStatus.Succeeded, run.Status);
        Assert.Equal(12, run.ItemsProcessed);
        Assert.Equal(3, run.ItemsSkipped);
        Assert.Equal(JobTrigger.Manual, run.Trigger);
        Assert.Equal(1, run.StartedByUserId);
        Assert.NotNull(run.FinishedAtUtc);
    }

    [Fact]
    public async Task StartAsync_JobThrows_SavesFailedWithError()
    {
        _job.Error = new InvalidOperationException("The monthly price is not set.");

        var runId = await _runner.StartAsync(_job.Key, JobTrigger.Schedule, null, CancellationToken.None);
        _job.Finish();
        var run = await WaitForEndAsync(runId);

        Assert.Equal(JobRunStatus.Failed, run.Status);
        Assert.Equal("The monthly price is not set.", run.Error);
        Assert.False(_runner.IsRunning(_job.Key)); // can be started again
    }

    [Fact]
    public async Task StartAsync_WhileRunning_ThrowsAlreadyRunning()
    {
        var runId = await _runner.StartAsync(_job.Key, JobTrigger.Schedule, null, CancellationToken.None);
        Assert.True(_runner.IsRunning(_job.Key));

        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            _runner.StartAsync(_job.Key, JobTrigger.Manual, 1, CancellationToken.None));
        Assert.Equal("jobs.already_running", ex.Code);

        _job.Finish();
        await WaitForEndAsync(runId);
    }

    [Fact]
    public async Task StartAsync_UnknownJob_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() =>
            _runner.StartAsync("no-such-job", JobTrigger.Manual, 1, CancellationToken.None));
    }

    [Fact]
    public async Task RecoverInterruptedRuns_MarksOldRunningRowsAsFailed()
    {
        using (var scope = _services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            db.JobRuns.Add(JobRunEntity.Start(_job.Key, JobTrigger.Schedule, null, _clock.GetUtcNow().UtcDateTime));
            await db.SaveChangesAsync();
        }

        await _runner.RecoverInterruptedRunsAsync(CancellationToken.None);

        using var check = _services.CreateScope();
        var run = await check.ServiceProvider.GetRequiredService<DatabaseContext>().JobRuns.SingleAsync();
        Assert.Equal(JobRunStatus.Failed, run.Status);
        Assert.StartsWith("Interrupted", run.Error);
    }

    /// <summary>Waits until the test calls Finish(), then returns Result or throws Error.</summary>
    private sealed class FakeJob : IBackgroundJob
    {
        private readonly TaskCompletionSource _finish = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public string Key => "fake-job";
        public JobSchedule Schedule { get; } = JobSchedule.Daily(new TimeOnly(9, 0));
        public JobResult Result { get; set; } = new(0);
        public Exception? Error { get; set; }

        public void Finish() => _finish.TrySetResult();

        public async Task<JobResult> RunAsync(CancellationToken ct)
        {
            await _finish.Task.WaitAsync(TimeSpan.FromSeconds(5), ct);
            if (Error is not null)
                throw Error;
            return Result;
        }
    }

    private sealed class FakeLifetime : IHostApplicationLifetime
    {
        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopping => CancellationToken.None;
        public CancellationToken ApplicationStopped => CancellationToken.None;
        public void StopApplication() { }
    }
}
