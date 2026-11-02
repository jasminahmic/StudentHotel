using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Create;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Delete;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Lift;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Update;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.Candidates;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.GetById;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.List;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Blacklist: reception and admin add, edit and lift entries;
/// only admin can delete an entry that was added by mistake.
/// An active entry blocks move-in.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
public class BlacklistController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateBlacklistEntryCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateBlacklistEntryCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    /// <summary>
    /// POST /Blacklist/5/lift -> takes the student off the blacklist, the entry stays as history
    /// </summary>
    [HttpPost("{id:int}/lift")]
    public async Task Lift(int id, LiftBlacklistEntryCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteBlacklistEntryCommand { Id = id }, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetBlacklistEntryByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetBlacklistEntryByIdQuery { Id = id }, ct); // NotFoundException -> 404
    }

    [HttpGet]
    public async Task<PageResult<ListBlacklistEntriesQueryDto>> List([FromQuery] ListBlacklistEntriesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /Blacklist/candidates?search=emir -> students who are not on the blacklist (autocomplete)
    /// </summary>
    [HttpGet("candidates")]
    public async Task<List<GetBlacklistCandidatesQueryDto>> Candidates([FromQuery] GetBlacklistCandidatesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
