namespace StudentHotel.Application.Modules.Finance.Payments.Commands.MarkAsPaid;

public sealed class MarkChargeAsPaidCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<MarkChargeAsPaidCommand>
{
    public async Task Handle(MarkChargeAsPaidCommand request, CancellationToken ct)
    {
        var charge = await ctx.MonthlyCharges
            .FirstOrDefaultAsync(x => x.Id == request.MonthlyChargeId, ct)
            ?? throw new StudentHotelNotFoundException("Charge not found.");

        if (charge.Status == ChargeStatus.Paid)
            throw new StudentHotelBusinessRuleException("payments.already_paid", "This charge is already paid.");

        var now = clock.GetUtcNow().UtcDateTime;
        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        // The full amount of the charge; partial payments are not supported
        ctx.Payments.Add(PaymentEntity.Cash(charge.Id, charge.Amount, currentUser.UserId, note, now));
        charge.MarkAsPaid(now);

        await ctx.SaveChangesAsync(ct);
    }
}
