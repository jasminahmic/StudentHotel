using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Application.Modules.Jobs.Queries.ListRuns;

public sealed class ListJobRunsQueryDto
{
    public required int Id { get; init; }
    public required string JobKey { get; init; }
    public required JobTrigger Trigger { get; init; }

    /// <summary>Admin who pressed "Run now"; null for scheduled runs.</summary>
    public string? StartedByName { get; init; }

    public required DateTime StartedAtUtc { get; init; }
    public DateTime? FinishedAtUtc { get; init; }
    public required JobRunStatus Status { get; init; }
    public required int ItemsProcessed { get; init; }
    public required int ItemsSkipped { get; init; }
    public required int ItemsFailed { get; init; }
    public string? Error { get; init; }
}
