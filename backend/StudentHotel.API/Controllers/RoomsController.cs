using StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Create;
using StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Delete;
using StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Update;
using StudentHotel.Application.Modules.Accommodation.Rooms.Queries.Details;
using StudentHotel.Application.Modules.Accommodation.Rooms.Queries.GetById;
using StudentHotel.Application.Modules.Accommodation.Rooms.Queries.List;
using StudentHotel.Application.Modules.Accommodation.Rooms.Queries.RoomNumberExists;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Rooms: admin manages them, reception can only read them.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
public class RoomsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<ActionResult<int>> Create(CreateRoomCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Update(int id, UpdateRoomCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteRoomCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    [HttpGet("{id:int}")]
    public async Task<GetRoomByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetRoomByIdQuery { Id = id }, ct); // NotFoundException -> 404
    }

    /// <summary>
    /// GET /Rooms/5/details -> room with its current residents and past contracts
    /// </summary>
    [HttpGet("{id:int}/details")]
    public async Task<GetRoomDetailsQueryDto> Details(int id, CancellationToken ct)
    {
        return await sender.Send(new GetRoomDetailsQuery { Id = id }, ct); // NotFoundException -> 404
    }

    [HttpGet]
    public async Task<PageResult<ListRoomsQueryDto>> List([FromQuery] ListRoomsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /Rooms/room-number-exists?roomNumber=101&amp;excludeId=5 -> true / false
    /// </summary>
    [HttpGet("room-number-exists")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<bool> RoomNumberExists([FromQuery] RoomNumberExistsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
