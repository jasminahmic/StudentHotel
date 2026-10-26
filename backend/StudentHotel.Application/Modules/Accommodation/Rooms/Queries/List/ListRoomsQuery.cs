namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.List;

/// <summary>
/// Paged list of rooms with 5 optional filters. A filter that is null is not applied.
/// </summary>
public sealed class ListRoomsQuery : BasePagedQuery<ListRoomsQueryDto>
{
    /// <summary>Part of the room number (e.g. "10" finds 101, 102, 210).</summary>
    public string? Search { get; init; }
    public int? Floor { get; init; }
    public int? Capacity { get; init; }
    public bool? HasPrivateBathroom { get; init; }
    public bool? IsActive { get; init; }
}
