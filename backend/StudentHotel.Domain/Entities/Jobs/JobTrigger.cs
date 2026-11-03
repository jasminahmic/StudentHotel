namespace StudentHotel.Domain.Entities.Jobs;

/// <summary>
/// Who started a job run.
/// </summary>
public enum JobTrigger
{
    /// <summary>The scheduler, at the job's planned time (or later, if the API was off then).</summary>
    Schedule = 1,

    /// <summary>The admin, with "Run now" on the job status page.</summary>
    Manual = 2
}
