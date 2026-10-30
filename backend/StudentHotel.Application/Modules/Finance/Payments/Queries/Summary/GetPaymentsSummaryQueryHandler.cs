namespace StudentHotel.Application.Modules.Finance.Payments.Queries.Summary;

public sealed class GetPaymentsSummaryQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<GetPaymentsSummaryQuery, GetPaymentsSummaryQueryDto>
{
    public async Task<GetPaymentsSummaryQueryDto> Handle(GetPaymentsSummaryQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        // One month has one charge per resident (a few hundred at most), so they are counted in memory
        var charges = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Year == today.Year && x.Month == today.Month)
            .Select(x => new { x.Amount, x.Status, x.DueDate })
            .ToListAsync(ct);

        var paid = charges.Where(x => x.Status == ChargeStatus.Paid).ToList();
        var unpaid = charges.Where(x => x.Status == ChargeStatus.Unpaid).ToList();

        return new GetPaymentsSummaryQueryDto
        {
            Year = today.Year,
            Month = today.Month,
            PaidCount = paid.Count,
            PaidTotal = paid.Sum(x => x.Amount),
            UnpaidCount = unpaid.Count,
            UnpaidTotal = unpaid.Sum(x => x.Amount),
            OverdueCount = unpaid.Count(x => x.DueDate < today)
        };
    }
}
