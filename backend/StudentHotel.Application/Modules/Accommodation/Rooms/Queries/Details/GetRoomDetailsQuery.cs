namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.Details;

/// <summary>
/// Room details page: the room, who lives in it now and who lived in it before.
/// </summary>
public class GetRoomDetailsQuery : IRequest<GetRoomDetailsQueryDto>
{
    public required int Id { get; set; }

    /// <summary>The history shows only the latest ended contracts.</summary>
    public const int MaxPastContracts = 20;
}
