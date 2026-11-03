namespace StudentHotel.Application.Modules.Jobs.Commands.Run;

/// <summary>
/// Admin's "Run now" on the job status page: starts a job at once, outside its schedule.
/// Returns immediately; the page shows the run as Running until it ends.
/// </summary>
public sealed class RunJobCommand : IRequest<RunJobResultDto>
{
    public required string JobKey { get; init; }
}

public sealed class RunJobResultDto
{
    public required int RunId { get; init; }
}
