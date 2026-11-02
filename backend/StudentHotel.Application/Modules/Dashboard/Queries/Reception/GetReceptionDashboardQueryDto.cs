namespace StudentHotel.Application.Modules.Dashboard.Queries.Reception;

public sealed class GetReceptionDashboardQueryDto
{
    public required DateOnly Today { get; init; }

    // === Beds (active rooms only; free beds are calculated, never stored) ===
    public required int ActiveRooms { get; init; }
    public required int TotalBeds { get; init; }
    public required int OccupiedBeds { get; init; }
    public required int FreeBeds { get; init; }
    public required int RoomsWithFreeBed { get; init; }

    // === People ===
    /// <summary>Students living here now (active contracts).</summary>
    public required int Residents { get; init; }

    /// <summary>Students who could move in: no active contract, account enabled, not blacklisted.</summary>
    public required int StudentsWithoutRoom { get; init; }

    /// <summary>Students away today (absence notice), and the first few by return date.</summary>
    public required int AwayNowCount { get; init; }
    public required List<DashboardAwayDto> AwayNow { get; init; }

    /// <summary>Active contracts whose planned end date is within the next 30 days.</summary>
    public required int UpcomingMoveOutsCount { get; init; }
    public required List<DashboardMoveOutDto> UpcomingMoveOuts { get; init; }

    public required int ActiveBlacklistEntries { get; init; }

    // === This month's charges ===
    public required DashboardChargesDto Charges { get; init; }

    // === Settings (null = not set yet) ===
    public decimal? MonthlyPrice { get; init; }
    public int? DueDay { get; init; }
}

public sealed class DashboardChargesDto
{
    public required int Year { get; init; }
    public required int Month { get; init; }

    public required int PaidCount { get; init; }
    public required decimal PaidTotal { get; init; }
    public required int UnpaidCount { get; init; }
    public required decimal UnpaidTotal { get; init; }

    /// <summary>Unpaid charges whose due date has passed.</summary>
    public required int OverdueCount { get; init; }

    /// <summary>Residents who should have a charge for this month but do not have one yet
    /// (reception has not generated this month's charges yet).</summary>
    public required int ResidentsWithoutCharge { get; init; }
}

public sealed class DashboardAwayDto
{
    public required string StudentName { get; init; }
    public required int RoomId { get; init; }
    public required string RoomNumber { get; init; }
    public required DateOnly ReturnDate { get; init; }
}

public sealed class DashboardMoveOutDto
{
    public required int ContractId { get; init; }
    public required string StudentName { get; init; }
    public required int RoomId { get; init; }
    public required string RoomNumber { get; init; }
    public required DateOnly PlannedEndDate { get; init; }
}
