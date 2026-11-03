using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Application.Modules.Jobs.Queries.ListRuns;

/// <summary>
/// Paged job history for the job status page (newest first by default). A filter that is null is not applied.
/// </summary>
public sealed class ListJobRunsQuery : BasePagedQuery<ListJobRunsQueryDto>
{
    public string? JobKey { get; init; }
    public JobRunStatus? Status { get; init; }
    public JobTrigger? Trigger { get; init; }

    /// <summary>Runs started on or after this day (hotel's local time).</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Runs started on or before this day (hotel's local time).</summary>
    public DateOnly? DateTo { get; init; }
}
