namespace StudentHotel.Domain.Entities.Jobs;

/// <summary>
/// State of one job run.
/// </summary>
public enum JobRunStatus
{
    Running = 1,
    Succeeded = 2,

    /// <summary>The job threw an error, or the API stopped while it was running.</summary>
    Failed = 3
}
