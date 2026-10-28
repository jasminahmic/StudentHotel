using StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;
using StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveOut;
using StudentHotel.Application.Modules.Accommodation.Contracts.Queries.FreeRooms;
using StudentHotel.Application.Modules.Accommodation.Contracts.Queries.GetById;
using StudentHotel.Application.Modules.Accommodation.Contracts.Queries.List;
using StudentHotel.Application.Modules.Accommodation.Contracts.Queries.StudentsWithoutRoom;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Accommodation contracts: reception and admin move students in and out.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
public class ContractsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// POST /Contracts -> move a student into a room
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<int>> MoveIn(MoveInCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    /// <summary>
    /// POST /Contracts/5/move-out -> end the contract and free the bed
    /// </summary>
    [HttpPost("{id:int}/move-out")]
    public async Task MoveOut(int id, MoveOutCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.ContractId = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpGet("{id:int}")]
    public async Task<GetContractByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetContractByIdQuery { Id = id }, ct); // NotFoundException -> 404
    }

    [HttpGet]
    public async Task<PageResult<ListContractsQueryDto>> List([FromQuery] ListContractsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /Contracts/free-rooms -> active rooms with at least one free bed
    /// </summary>
    [HttpGet("free-rooms")]
    public async Task<List<GetFreeRoomsQueryDto>> FreeRooms(CancellationToken ct)
    {
        return await sender.Send(new GetFreeRoomsQuery(), ct);
    }

    /// <summary>
    /// GET /Contracts/students-without-room?search=emir -> students who can move in
    /// </summary>
    [HttpGet("students-without-room")]
    public async Task<List<GetStudentsWithoutRoomQueryDto>> StudentsWithoutRoom(
        [FromQuery] GetStudentsWithoutRoomQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
