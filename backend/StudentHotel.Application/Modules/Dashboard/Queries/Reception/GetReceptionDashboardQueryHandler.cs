namespace StudentHotel.Application.Modules.Dashboard.Queries.Reception;

/// <summary>
/// Read-only numbers for the reception start page. The rules are the same as on the
/// detail pages (rooms, absences, charges), so the numbers match what those pages show.
/// One DbContext cannot run two queries at the same time, so the queries run one after another.
/// </summary>
public sealed class GetReceptionDashboardQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<GetReceptionDashboardQuery, GetReceptionDashboardQueryDto>
{
    public async Task<GetReceptionDashboardQueryDto> Handle(GetReceptionDashboardQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        // === Beds: every active contract takes one bed (same rule as the rooms list) ===
        var rooms = await ctx.Rooms
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => new
            {
                x.Capacity,
                Occupied = x.Contracts.Count(c => c.Status == ContractStatus.Active)
            })
            .ToListAsync(ct);

        var totalBeds = rooms.Sum(x => x.Capacity);
        var occupiedBeds = rooms.Sum(x => Math.Min(x.Occupied, x.Capacity));

        // === People ===
        var activeContracts = ctx.Contracts.Where(x => x.Status == ContractStatus.Active);

        var residents = await activeContracts.CountAsync(ct);

        // Same rule as the move-in student list (GetStudentsWithoutRoomQueryHandler)
        var studentsWithoutRoom = await ctx.Users
            .Where(x => x.IsStudent && x.IsEnabled)
            .Where(x => !ctx.Contracts.Any(c => c.StudentId == x.Id && c.Status == ContractStatus.Active))
            .Where(x => !ctx.BlacklistEntries.Any(b => b.StudentId == x.Id && b.LiftedAtUtc == null))
            .CountAsync(ct);

        // Same rule as the "Away" filter on the absences page
        var awayNow = ctx.AbsenceNotices
            .AsNoTracking()
            .Where(x => x.Contract.Status == ContractStatus.Active && x.LeaveDate <= today && x.ReturnDate > today);

        var awayNowCount = await awayNow.CountAsync(ct);
        var awayNowList = await awayNow
            .OrderBy(x => x.ReturnDate)
            .ThenBy(x => x.Id)
            .Take(GetReceptionDashboardQuery.ListSize)
            .Select(x => new DashboardAwayDto
            {
                StudentName = x.Contract.Student.Firstname + " " + x.Contract.Student.Lastname,
                RoomId = x.Contract.RoomId,
                RoomNumber = x.Contract.Room.RoomNumber,
                ReturnDate = x.ReturnDate
            })
            .ToListAsync(ct);

        // Planned end is today or in the next 30 days (or already passed, but the student is still here)
        var moveOutLimit = today.AddDays(GetReceptionDashboardQuery.MoveOutWindowDays);
        var upcomingMoveOuts = activeContracts
            .AsNoTracking()
            .Where(x => x.PlannedEndDate <= moveOutLimit);

        var upcomingMoveOutsCount = await upcomingMoveOuts.CountAsync(ct);
        var upcomingMoveOutsList = await upcomingMoveOuts
            .OrderBy(x => x.PlannedEndDate)
            .ThenBy(x => x.Id)
            .Take(GetReceptionDashboardQuery.ListSize)
            .Select(x => new DashboardMoveOutDto
            {
                ContractId = x.Id,
                StudentName = x.Student.Firstname + " " + x.Student.Lastname,
                RoomId = x.RoomId,
                RoomNumber = x.Room.RoomNumber,
                PlannedEndDate = x.PlannedEndDate
            })
            .ToListAsync(ct);

        var activeBlacklistEntries = await ctx.BlacklistEntries
            .CountAsync(x => x.LiftedAtUtc == null, ct);

        // === This month's charges (same numbers as GET /Payments/summary) ===
        var charges = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Year == today.Year && x.Month == today.Month)
            .Select(x => new { x.Amount, x.Status, x.DueDate })
            .ToListAsync(ct);

        var paid = charges.Where(x => x.Status == ChargeStatus.Paid).ToList();
        var unpaid = charges.Where(x => x.Status == ChargeStatus.Unpaid).ToList();

        // Same rule as generating charges: active contracts that start by the last day of the month
        var lastDayOfMonth = new DateOnly(today.Year, today.Month, 1).AddMonths(1).AddDays(-1);
        var residentsWithoutCharge = await activeContracts
            .Where(x => x.StartDate <= lastDayOfMonth)
            .Where(x => !ctx.MonthlyCharges.Any(m => m.ContractId == x.Id && m.Year == today.Year && m.Month == today.Month))
            .CountAsync(ct);

        var settings = await ctx.AppSettings
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(ct);

        return new GetReceptionDashboardQueryDto
        {
            Today = today,
            ActiveRooms = rooms.Count,
            TotalBeds = totalBeds,
            OccupiedBeds = occupiedBeds,
            FreeBeds = totalBeds - occupiedBeds,
            RoomsWithFreeBed = rooms.Count(x => x.Occupied < x.Capacity),
            Residents = residents,
            StudentsWithoutRoom = studentsWithoutRoom,
            AwayNowCount = awayNowCount,
            AwayNow = awayNowList,
            UpcomingMoveOutsCount = upcomingMoveOutsCount,
            UpcomingMoveOuts = upcomingMoveOutsList,
            ActiveBlacklistEntries = activeBlacklistEntries,
            Charges = new DashboardChargesDto
            {
                Year = today.Year,
                Month = today.Month,
                PaidCount = paid.Count,
                PaidTotal = paid.Sum(x => x.Amount),
                UnpaidCount = unpaid.Count,
                UnpaidTotal = unpaid.Sum(x => x.Amount),
                OverdueCount = unpaid.Count(x => x.DueDate < today),
                ResidentsWithoutCharge = residentsWithoutCharge
            },
            MonthlyPrice = settings?.MonthlyPrice,
            DueDay = settings?.DueDay
        };
    }
}
