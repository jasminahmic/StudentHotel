namespace StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;

public sealed class ConfirmStripePaymentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IStripePaymentGateway gateway,
    StripePaymentRecorder recorder)
    : IRequestHandler<ConfirmStripePaymentCommand, ConfirmStripePaymentResultDto>
{
    public async Task<ConfirmStripePaymentResultDto> Handle(ConfirmStripePaymentCommand request, CancellationToken ct)
    {
        if (!gateway.IsConfigured)
            throw new StudentHotelBusinessRuleException("payments.not_configured", "Online payment is not set up yet.");

        var session = await gateway.GetSessionAsync(request.SessionId, ct);

        // The session must be for one of the logged-in student's own charges
        var charge = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Id == session.MonthlyChargeId && x.Contract.StudentId == currentUser.UserId)
            .Select(x => new { x.Id, x.Year, x.Month, x.Amount })
            .FirstOrDefaultAsync(ct)
            ?? throw new StudentHotelNotFoundException("Payment not found.");

        if (session.IsPaid)
            await recorder.RecordAsync(session, ct);

        return new ConfirmStripePaymentResultDto
        {
            MonthlyChargeId = charge.Id,
            Year = charge.Year,
            Month = charge.Month,
            Amount = charge.Amount,
            IsPaid = session.IsPaid
        };
    }
}
