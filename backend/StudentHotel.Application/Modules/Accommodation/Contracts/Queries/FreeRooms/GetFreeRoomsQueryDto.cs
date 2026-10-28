namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.FreeRooms;

public sealed class GetFreeRoomsQueryDto
{
    public required int Id { get; init; }
    public required string RoomNumber { get; init; }
    public required int Floor { get; init; }
    public required int Capacity { get; init; }
    public required bool HasPrivateBathroom { get; init; }
    public required int FreeBeds { get; init; }
}
