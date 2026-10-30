namespace StudentHotel.Application.Abstractions;

/// <summary>
/// Talks to Stripe (story #11). The implementation with the Stripe.net library lives in
/// Infrastructure, so handlers do not depend on Stripe types and can be tested with a fake.
/// </summary>
public interface IStripePaymentGateway
{
    /// <summary>false = no secret key in the settings; paying online is not possible.</summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Creates a Stripe Checkout Session (Stripe's own payment page) for one monthly charge.
    /// The student is redirected to the returned URL.
    /// </summary>
    Task<StripeCheckoutSession> CreateCheckoutSessionAsync(StripeCheckoutRequest request, CancellationToken ct);

    /// <summary>
    /// Reads a Checkout Session from Stripe, to check that it was really paid.
    /// </summary>
    Task<StripeSessionInfo> GetSessionAsync(string sessionId, CancellationToken ct);

    /// <summary>
    /// Checks the webhook signature and reads the paid session from the event.
    /// Returns null for events that do not complete a payment.
    /// </summary>
    StripeSessionInfo? ReadPaidSessionFromWebhook(string json, string? signatureHeader);
}

/// <summary>What to pay: one monthly charge.</summary>
public sealed record StripeCheckoutRequest(
    int MonthlyChargeId,
    decimal Amount,
    string Description,
    string CustomerEmail,
    string SuccessUrl,
    string CancelUrl);

public sealed record StripeCheckoutSession(string SessionId, string Url);

/// <summary>A Checkout Session as Stripe reports it.</summary>
public sealed record StripeSessionInfo(
    string SessionId,
    bool IsPaid,
    int? MonthlyChargeId,
    decimal AmountPaid,
    string? PaymentIntentId);
