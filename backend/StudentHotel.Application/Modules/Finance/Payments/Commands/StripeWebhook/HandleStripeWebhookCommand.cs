namespace StudentHotel.Application.Modules.Finance.Payments.Commands.StripeWebhook;

/// <summary>
/// Stripe calls our API when a Checkout Session is paid. This saves the payment even if the
/// student closes the browser before coming back to the app. The signature header proves
/// that the call really comes from Stripe.
/// </summary>
public sealed class HandleStripeWebhookCommand : IRequest
{
    /// <summary>Raw request body, exactly as Stripe sent it (needed for the signature check).</summary>
    public required string Json { get; init; }

    /// <summary>Value of the Stripe-Signature header.</summary>
    public string? Signature { get; init; }
}
