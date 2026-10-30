using Microsoft.Extensions.Options;
using StudentHotel.Shared.Options;

namespace StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;

public sealed class StartStripeCheckoutCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IStripePaymentGateway gateway,
    IOptions<StripeOptions> stripeOptions)
    : IRequestHandler<StartStripeCheckoutCommand, StartStripeCheckoutResultDto>
{
    public async Task<StartStripeCheckoutResultDto> Handle(StartStripeCheckoutCommand request, CancellationToken ct)
    {
        if (!gateway.IsConfigured)
            throw new StudentHotelBusinessRuleException("payments.not_configured", "Online payment is not set up yet.");

        // Only the student's own charge; someone else's charge looks the same as a missing one
        var charge = await ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Id == request.MonthlyChargeId && x.Contract.StudentId == currentUser.UserId)
            .Select(x => new
            {
                x.Id,
                x.Year,
                x.Month,
                x.Amount,
                x.Status,
                x.Contract.Student.Email,
                x.Contract.Room.RoomNumber
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new StudentHotelNotFoundException("Charge not found.");

        if (charge.Status == ChargeStatus.Paid)
            throw new StudentHotelBusinessRuleException("payments.already_paid", "This charge is already paid.");

        // Stripe replaces {CHECKOUT_SESSION_ID} with the real session id, so the
        // "My charges" page knows which payment to confirm when the student comes back
        var myCharges = $"{stripeOptions.Value.ReturnBaseUrl.TrimEnd('/')}/student/charges";

        var session = await gateway.CreateCheckoutSessionAsync(new StripeCheckoutRequest(
            MonthlyChargeId: charge.Id,
            Amount: charge.Amount,
            Description: $"StudentHotel – room {charge.RoomNumber}, {charge.Month:D2}/{charge.Year}",
            CustomerEmail: charge.Email,
            SuccessUrl: $"{myCharges}?payment=success&session_id={{CHECKOUT_SESSION_ID}}",
            CancelUrl: $"{myCharges}?payment=cancelled"), ct);

        return new StartStripeCheckoutResultDto { CheckoutUrl = session.Url };
    }
}
