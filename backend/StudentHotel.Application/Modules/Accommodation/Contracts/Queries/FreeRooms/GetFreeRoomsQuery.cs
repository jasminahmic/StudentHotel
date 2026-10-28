namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.FreeRooms;

/// <summary>
/// Rooms a student can move into: active rooms with at least one free bed.
/// Used by the room picker on the move-in form.
/// </summary>
public sealed class GetFreeRoomsQuery : IRequest<List<GetFreeRoomsQueryDto>>
{
}
