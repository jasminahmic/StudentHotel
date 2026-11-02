using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.Create;
using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.End;
using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.List;
using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.My;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Absence notices: a student reports leaving and returning;
/// reception and admin see who is away.
/// </summary>
[ApiController]
[Route("[controller]")]
public class AbsenceNoticesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// POST /AbsenceNotices -> the logged-in student reports an absence
    /// </summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<ActionResult> Create(CreateAbsenceNoticeCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    /// <summary>
    /// POST /AbsenceNotices/5/end -> "I'm back" or "Cancel" on the student's own notice
    /// </summary>
    [HttpPost("{id:int}/end")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task End(int id, CancellationToken ct)
    {
        await sender.Send(new EndAbsenceNoticeCommand { Id = id }, ct);
    }

    /// <summary>
    /// GET /AbsenceNotices/my -> the logged-in student's own notices
    /// </summary>
    [HttpGet("my")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<PageResult<ListMyAbsenceNoticesQueryDto>> My([FromQuery] ListMyAbsenceNoticesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /AbsenceNotices?status=2 -> who is away, for reception and admin
    /// </summary>
    [HttpGet]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<PageResult<ListAbsenceNoticesQueryDto>> List([FromQuery] ListAbsenceNoticesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
