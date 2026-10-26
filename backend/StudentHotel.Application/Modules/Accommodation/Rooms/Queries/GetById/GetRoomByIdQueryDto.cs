namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.GetById;

public class GetRoomByIdQueryDto
{
    public required int Id { get; init; }
    public required string RoomNumber { get; init; }
    public required int Floor { get; init; }
    public required int Capacity { get; init; }
    public required bool HasPrivateBathroom { get; init; }
    public required bool IsActive { get; init; }
    public required string? Note { get; init; }
}
