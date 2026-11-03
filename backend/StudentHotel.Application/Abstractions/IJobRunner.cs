using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Application.Abstractions;

/// <summary>
/// Starts background jobs (story #15). Used by the scheduler and by the admin's "Run now".
/// The implementation (Infrastructure: JobRunner) saves a JobRun row, runs the job on a
/// background thread with its own DI scope, and saves the result or the error.
/// </summary>
public interface IJobRunner
{
    /// <summary>
    /// Starts the job and returns right away with the new run's id; the job keeps running in the background.
    /// Unknown key -> StudentHotelNotFoundException. Already running -> rule "jobs.already_running".
    /// </summary>
    Task<int> StartAsync(string jobKey, JobTrigger trigger, int? startedByUserId, CancellationToken ct);

    bool IsRunning(string jobKey);
}
