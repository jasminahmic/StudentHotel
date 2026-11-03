using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Application.Modules.Jobs.Commands.Run;

public sealed class RunJobCommandHandler(IJobRunner jobRunner, IAppCurrentUser currentUser)
    : IRequestHandler<RunJobCommand, RunJobResultDto>
{
    public async Task<RunJobResultDto> Handle(RunJobCommand request, CancellationToken ct)
    {
        var runId = await jobRunner.StartAsync(request.JobKey, JobTrigger.Manual, currentUser.UserId, ct);

        return new RunJobResultDto { RunId = runId };
    }
}
