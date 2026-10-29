namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.MySummary;

public sealed class GetMyChargesSummaryQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<GetMyChargesSummaryQuery, GetMyChargesSummaryQueryDto>
{
    public async Task<GetMyChargesSummaryQueryDto> Handle(GetMyChargesSummaryQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        // A student has only a few unpaid charges, so they are summed in memory
        var unpaid = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Contract.StudentId == currentUser.UserId && x.Status == ChargeStatus.Unpaid)
            .Select(x => new { x.Amount, x.DueDate })
            .ToListAsync(ct);

        return new GetMyChargesSummaryQueryDto
        {
            UnpaidCount = unpaid.Count,
            UnpaidTotal = unpaid.Sum(x => x.Amount),
            OverdueCount = unpaid.Count(x => x.DueDate < today)
        };
    }
}
