namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.Details;

public class GetRoomDetailsQueryDto
{
    public required int Id { get; init; }
    public required string RoomNumber { get; init; }
    public required int Floor { get; init; }
    public required int Capacity { get; init; }
    public required bool HasPrivateBathroom { get; init; }
    public required bool IsActive { get; init; }
    public string? Note { get; init; }

    /// <summary>Students living in the room now (active contracts), one bed each.</summary>
    public required List<RoomResidentDto> Residents { get; init; }

    /// <summary>Latest ended contracts, newest move-out first.</summary>
    public required List<RoomPastContractDto> PastContracts { get; init; }

    public int FreeBeds => Math.Max(Capacity - Residents.Count, 0);
}

public class RoomResidentDto
{
    public required int ContractId { get; init; }
    public required int StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly PlannedEndDate { get; init; }
    public string? Note { get; init; }
}

public class RoomPastContractDto
{
    public required int ContractId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? EndNote { get; init; }
}
