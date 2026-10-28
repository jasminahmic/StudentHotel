namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.List;

public sealed class ListRoomsQueryDto
{
    public required int Id { get; init; }
    public required string RoomNumber { get; init; }
    public required int Floor { get; init; }
    public required int Capacity { get; init; }

    /// <summary>Beds taken by active contracts.</summary>
    public required int OccupiedBeds { get; init; }
    public required bool HasPrivateBathroom { get; init; }
    public required bool IsActive { get; init; }
}
