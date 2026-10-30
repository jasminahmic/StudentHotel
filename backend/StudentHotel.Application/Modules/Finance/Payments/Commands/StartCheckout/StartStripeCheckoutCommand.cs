namespace StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;

/// <summary>
/// The logged-in student starts paying one of their unpaid monthly charges.
/// Returns the address of Stripe's payment page; the frontend redirects the student there.
/// </summary>
public sealed class StartStripeCheckoutCommand : IRequest<StartStripeCheckoutResultDto>
{
    public int MonthlyChargeId { get; set; }
}
