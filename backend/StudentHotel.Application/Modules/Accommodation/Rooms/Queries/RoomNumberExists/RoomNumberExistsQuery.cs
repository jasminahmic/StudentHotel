namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.RoomNumberExists;

/// <summary>
/// Used by the async validator on the room form: "room number already exists".
/// </summary>
public sealed class RoomNumberExistsQuery : IRequest<bool>
{
    public required string RoomNumber { get; init; }

    /// <summary>In edit mode: the room being edited, so its own number is not reported as taken.</summary>
    public int? ExcludeId { get; init; }
}
