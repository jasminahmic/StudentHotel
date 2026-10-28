namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

public class GenerateMonthlyChargesCommandHandler(IAppDbContext ctx)
    : IRequestHandler<GenerateMonthlyChargesCommand, GenerateMonthlyChargesResultDto>
{
    public async Task<GenerateMonthlyChargesResultDto> Handle(GenerateMonthlyChargesCommand request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings.FirstOrDefaultAsync(ct);

        if (settings is null)
            throw new StudentHotelBusinessRuleException("charges.settings_missing", "The monthly price is not set. Set it on the settings page first.");

        var firstDay = new DateOnly(request.Year, request.Month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);

        // Lived in the room at least one day this month: moved in by the last day,
        // and still living there or moved out on/after the first day.
        // So a student who moved out gets no charges for the months after the move-out.
        var contractIds = await ctx.Contracts
            .Where(x => x.StartDate <= lastDay
                     && (x.Status == ContractStatus.Active || x.EndDate >= firstDay))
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
