namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

public class GenerateMonthlyChargesCommandHandler(IAppDbContext ctx)
    : IRequestHandler<GenerateMonthlyChargesCommand, GenerateMonthlyChargesResultDto>
{
    public async Task<GenerateMonthlyChargesResultDto> Handle(GenerateMonthlyChargesCommand request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings.FirstOrDefaultAsync(ct);

        if (settings is null)
            throw new StudentHotelBusinessRuleException("charges.settings_missing", "The monthly price is not set. Set it on the settings page first.");

        var lastDay = new DateOnly(request.Year, request.Month, 1).AddMonths(1).AddDays(-1);

        // Only active contracts (moved in, not moved out yet) that start by the last day of the month.
        // A student who moved out (Ended) gets no new charges.
        var contractIds = await ctx.Contracts
            .Where(x => x.Status == ContractStatus.Active && x.StartDate <= lastDay)
            .Select(x => x.Id)
            .ToListAsync(ct);

        var alreadyCharged = await ctx.MonthlyCharges
            .Where(x => x.Year == request.Year && x.Month == request.Month)
            .Select(x => x.ContractId)
            .ToListAsync(ct);

        var newContractIds = contractIds.Except(alreadyCharged).ToList();

        foreach (var contractId in newContractIds)
            ctx.MonthlyCharges.Add(MonthlyChargeEntity.Create(contractId, request.Year, request.Month, settings));

        await ctx.SaveChangesAsync(ct);

        return new GenerateMonthlyChargesResultDto
        {
            Created = newContractIds.Count,
            Skipped = contractIds.Count - newContractIds.Count
        };
    }
}
