using StudentHotel.Application.Modules.Jobs.Commands.Run;
using StudentHotel.Application.Modules.Jobs.Queries.ListRuns;
using StudentHotel.Application.Modules.Jobs.Queries.Overview;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Background jobs (story #15), admin only: the job status page shows each job's state and
/// history, and the admin can start a job at once with "Run now".
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthPolicies.Admin)]
public class JobsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// GET /Jobs -> one entry per job: schedule, running now?, latest run, next run
    /// </summary>
    [HttpGet]
    public async Task<List<GetJobsOverviewQueryDto>> Overview(CancellationToken ct)
    {
        return await sender.Send(new GetJobsOverviewQuery(), ct);
    }

    /// <summary>
    /// GET /Jobs/runs -> paged job history with filters
    /// </summary>
    [HttpGet("runs")]
    public async Task<PageResult<ListJobRunsQueryDto>> Runs([FromQuery] ListJobRunsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// POST /Jobs/{key}/run -> start the job now. 202 Accepted: it keeps running in the background.
    /// </summary>
    [HttpPost("{key}/run")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<ActionResult<RunJobResultDto>> Run(string key, CancellationToken ct)
    {
        var result = await sender.Send(new RunJobCommand { JobKey = key }, ct);
        return Accepted(result);
    }
}
