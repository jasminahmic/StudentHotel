namespace StudentHotel.Application.Modules.Dashboard.Queries.Charts;

/// <summary>
/// Numbers for the dashboard charts. Nothing new is stored: residents per month come from
/// the contract dates (StartDate / EndDate), the rest from charges, payments and rooms.
/// One DbContext cannot run two queries at the same time, so the queries run one after another.
/// </summary>
public sealed class GetDashboardChartsQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<GetDashboardChartsQuery, GetDashboardChartsQueryDto>
{
    public async Task<GetDashboardChartsQueryDto> Handle(GetDashboardChartsQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var thisMonth = new DateOnly(today.Year, today.Month, 1);
        var firstMonth = thisMonth.AddMonths(-(request.Months - 1));

        // Year * 12 + Month turns (year, month) into one number, so a range of months is a simple "between"
        var firstKey = firstMonth.Year * 12 + firstMonth.Month;
        var lastKey = thisMonth.Year * 12 + thisMonth.Month;

        // === Charges per month and status (summed in the database) ===
        var charges = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Year * 12 + x.Month >= firstKey && x.Year * 12 + x.Month <= lastKey)
            .GroupBy(x => new { x.Year, x.Month, x.Status })
            .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Status, Total = g.Sum(x => x.Amount) })
            .ToListAsync(ct);

        // === Contracts that overlap the period (only the dates are needed) ===
        // Living here on day d = moved in by d and not moved out yet (EndDate is the move-out day)
        var contracts = await ctx.Contracts
            .AsNoTracking()
            .Where(x => x.StartDate <= today && (x.EndDate == null || x.EndDate > firstMonth))
            .Select(x => new { x.StartDate, x.EndDate })
            .ToListAsync(ct);

        var months = new List<ChartMonthDto>();
        for (var month = firstMonth; month <= thisMonth; month = month.AddMonths(1))
        {
            // Last day of a past month; today for the current month
            var day = month == thisMonth ? today : month.AddMonths(1).AddDays(-1);

            months.Add(new ChartMonthDto
            {
                Year = month.Year,
                Month = month.Month,
                PaidAmount = charges
                    .Where(x => x.Year == month.Year && x.Month == month.Month && x.Status == ChargeStatus.Paid)
                    .Sum(x => x.Total),
                UnpaidAmount = charges
                    .Where(x => x.Year == month.Year && x.Month == month.Month && x.Status == ChargeStatus.Unpaid)
                    .Sum(x => x.Total),
                Residents = contracts.Count(c => c.StartDate <= day && (c.EndDate == null || c.EndDate > day))
            });
        }

        // === Payments by method since the 1st of the first month ===
        var fromUtc = new DateTime(firstMonth.Year, firstMonth.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var payments = await ctx.Payments
            .AsNoTracking()
            .Where(x => x.PaidAtUtc >= fromUtc)
            .GroupBy(x => x.Method)
            .Select(g => new { Method = g.Key, Count = g.Count(), Total = g.Sum(x => x.Amount) })
            .ToListAsync(ct);

        var stripe = payments.FirstOrDefault(x => x.Method == PaymentMethod.Stripe);
        var cash = payments.FirstOrDefault(x => x.Method == PaymentMethod.Cash);

        // === Beds per floor today (same rule as the rooms list: every active contract takes one bed) ===
        var rooms = await ctx.Rooms
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => new
            {
                x.Floor,
                x.Capacity,
                Occupied = x.Contracts.Count(c => c.Status == ContractStatus.Active)
            })
            .ToListAsync(ct);

        var floors = rooms
            .GroupBy(x => x.Floor)
            .OrderBy(g => g.Key)
            .Select(g => new ChartFloorDto
            {
                Floor = g.Key,
                TotalBeds = g.Sum(x => x.Capacity),
                OccupiedBeds = g.Sum(x => Math.Min(x.Occupied, x.Capacity))
            })
            .ToList();

        return new GetDashboardChartsQueryDto
        {
            Today = today,
            Months = months,
            TotalBedsNow = rooms.Sum(x => x.Capacity),
            PaymentMethods = new ChartPaymentMethodsDto
            {
                StripeCount = stripe?.Count ?? 0,
                StripeAmount = stripe?.Total ?? 0m,
                CashCount = cash?.Count ?? 0,
                CashAmount = cash?.Total ?? 0m
            },
            Floors = floors
        };
    }
}
