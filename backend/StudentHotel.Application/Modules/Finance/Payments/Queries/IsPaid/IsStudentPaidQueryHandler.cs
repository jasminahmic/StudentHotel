namespace StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;

public sealed class IsStudentPaidQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<IsStudentPaidQuery, IsStudentPaidQueryDto>
{
    public async Task<IsStudentPaidQueryDto> Handle(IsStudentPaidQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var year = request.Year ?? today.Year;
        var month = request.Month ?? today.Month;

        // A student has at most one active contract, but a charge of an ended contract
        // (moved out during the month) counts too
        var statuses = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Contract.StudentId == request.StudentId && x.Year == year && x.Month == month)
            .Select(x => x.Status)
            .ToListAsync(ct);

        return new IsStudentPaidQueryDto
        {
            StudentId = request.StudentId,
            Year = year,
            Month = month,
            HasCharge = statuses.Count > 0,
            IsPaid = statuses.Count > 0 && statuses.All(x => x == ChargeStatus.Paid)
        };
    }
}
