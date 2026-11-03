using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Jobs;

/// <summary>
/// One run of a background job (story #15), e.g. "monthly charges, 1 Dec 01:00, 12 created".
/// The scheduler writes a row when a job starts and updates it when the job ends.
/// The rows are the job history on the admin's job status page, and the scheduler
/// reads them to know whether a job has already run for its latest planned time.
/// </summary>
public class JobRunEntity : BaseEntity
{
    /// <summary>Which job ran (e.g. "monthly-charges"), see JobKeys in the Application layer.</summary>
    public string JobKey { get; set; } = default!;

    public JobTrigger Trigger { get; set; }

    /// <summary>Admin who pressed "Run now". Null when the scheduler started it.</summary>
    public int? StartedByUserId { get; set; }
    public StudentHotelUserEntity? StartedByUser { get; set; }

    public DateTime StartedAtUtc { get; set; }

    /// <summary>Null while the job is still running.</summary>
    public DateTime? FinishedAtUtc { get; set; }

    public JobRunStatus Status { get; set; } = JobRunStatus.Running;

    /// <summary>
    /// What the job did, as numbers (each job decides what they mean, e.g. charges created /
    /// already existing, or e-mails sent / failed). The frontend turns them into a translated text.
    /// </summary>
    public int ItemsProcessed { get; set; }
    public int ItemsSkipped { get; set; }
    public int ItemsFailed { get; set; }

    /// <summary>Error message when the run failed.</summary>
    public string? Error { get; set; }

    public static JobRunEntity Start(string jobKey, JobTrigger trigger, int? startedByUserId, DateTime startedAtUtc) =>
        new()
        {
            JobKey = jobKey,
            Trigger = trigger,
            StartedByUserId = startedByUserId,
            StartedAtUtc = startedAtUtc,
            Status = JobRunStatus.Running
        };

    public void Succeed(int processed, int skipped, int failed, DateTime finishedAtUtc)
    {
        Status = JobRunStatus.Succeeded;
        ItemsProcessed = processed;
        ItemsSkipped = skipped;
        ItemsFailed = failed;
        FinishedAtUtc = finishedAtUtc;
    }

    public void Fail(string error, DateTime finishedAtUtc)
    {
        Status = JobRunStatus.Failed;
        Error = error.Length > Constraints.ErrorMaxLength ? error[..Constraints.ErrorMaxLength] : error;
        FinishedAtUtc = finishedAtUtc;
    }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int JobKeyMaxLength = 50;
        public const int ErrorMaxLength = 1000;
    }
}
