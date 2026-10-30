namespace StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;

public sealed class StartStripeCheckoutResultDto
{
    /// <summary>Stripe's payment page for this charge.</summary>
    public required string CheckoutUrl { get; init; }
}
