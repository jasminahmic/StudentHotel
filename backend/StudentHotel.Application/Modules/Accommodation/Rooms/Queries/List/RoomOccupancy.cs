namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.List;

/// <summary>
/// Occupancy filter on the rooms list. Beds are taken by active contracts.
/// It does not look at IsActive: the status filter is for that.
/// </summary>
public enum RoomOccupancy
{
    /// <summary>At least one bed is free (the room may also be empty).</summary>
    HasFreeBed = 1,

    /// <summary>Every bed is taken.</summary>
    Full = 2,

    /// <summary>No one lives in the room.</summary>
    Empty = 3
}
