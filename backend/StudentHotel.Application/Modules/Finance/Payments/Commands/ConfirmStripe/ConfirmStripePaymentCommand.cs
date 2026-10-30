namespace StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;

/// <summary>
/// The student is back from Stripe's payment page. The backend asks Stripe whether the
/// session was really paid (the frontend's word is not enough) and, if so, saves the payment.
/// Safe to send twice (e.g. page refresh): an already saved payment is not saved again.
/// </summary>
public sealed class ConfirmStripePaymentCommand : IRequest<ConfirmStripePaymentResultDto>
{
    /// <summary>Stripe Checkout Session id from the return URL (cs_...).</summary>
    public string SessionId { get; set; } = string.Empty;
}
