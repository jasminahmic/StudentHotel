namespace StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveOut;

public class MoveOutCommandHandler(IAppDbContext ctx)
    : IRequestHandler<MoveOutCommand, Unit>
{
    public async Task<Unit> Handle(MoveOutCommand request, CancellationToken ct)
    {
        var contract = await ctx.Contracts
            .Where(x => x.Id == request.ContractId)
            .FirstOrDefaultAsync(ct);

        if (contract is null)
            throw new StudentHotelNotFoundException($"Contract (ID={request.ContractId}) not found.");

        // Someone else may have moved the student out a moment ago
        if (contract.Status != ContractStatus.Active)
            throw new StudentHotelBusinessRuleException("contracts.already_ended", "This student has already moved out.");

        // Same day is allowed (e.g. a move-in entered by mistake)
        if (request.EndDate < contract.StartDate)
            throw new StudentHotelBusinessRuleException(
                "contracts.end_before_start",
                $"Move-out date cannot be before the move-in date ({contract.StartDate:dd.MM.yyyy}).");

        // Ended contract = free bed: the bed count only looks at active contracts
        contract.Status = ContractStatus.Ended;
        contract.EndDate = request.EndDate;
        contract.EndNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        // No charges for the months after EndDate: GenerateMonthlyChargesCommandHandler
        // only charges contracts that are still active or ended on/after the 1st of the month

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
