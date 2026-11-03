using StudentHotel.Application.Modules.Jobs.Queries.ListRuns;

namespace StudentHotel.Application.Modules.Jobs.Queries.Overview;

public sealed class GetJobsOverviewQueryDto
{
    public required string Key { get; init; }

    public required JobScheduleKind ScheduleKind { get; init; }

    /// <summary>Day of the month for monthly jobs; 0 for daily jobs.</summary>
    public required int ScheduleDayOfMonth { get; init; }

    /// <summary>Local time of day, "HH:mm".</summary>
    public required string ScheduleTime { get; init; }

    public required bool IsRunning { get; init; }

    /// <summary>
    /// Next planned run. If a run was missed (the API was off), this is now:
    /// the scheduler runs it within a minute.
    /// </summary>
    public required DateTime NextRunAtUtc { get; init; }

    /// <summary>Null if the job has never run.</summary>
    public ListJobRunsQueryDto? LastRun { get; init; }

    public DateTime? LastSuccessAtUtc { get; init; }
}
