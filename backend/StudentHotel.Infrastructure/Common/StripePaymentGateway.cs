using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using StudentHotel.Application.Abstractions;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Shared.Options;

namespace StudentHotel.Infrastructure.Common;

/// <summary>
/// Stripe Checkout with the Stripe.net library (test mode).
/// The student pays on Stripe's own page, so card numbers never reach our app.
/// The charge id is stored in the session's metadata, so a paid session tells us which charge it pays.
/// </summary>
public sealed class StripePaymentGateway(
    IOptions<StripeOptions> options,
    TimeProvider clock,
    ILogger<StripePaymentGateway> logger) : IStripePaymentGateway
{
    private const string ChargeIdKey = "monthlyChargeId";

    /// <summary>A started payment page stays valid this long (Stripe allows 30 min - 24 h).</summary>
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromMinutes(30);

    private readonly StripeOptions _options = options.Value;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.SecretKey);

    public async Task<StripeCheckoutSession> CreateCheckoutSessionAsync(StripeCheckoutRequest request, CancellationToken ct)
    {
        var createOptions = new SessionCreateOptions
        {
            Mode = "payment",
            CustomerEmail = request.CustomerEmail,
            ClientReferenceId = request.MonthlyChargeId.ToString(),
            Metadata = new Dictionary<string, string> { [ChargeIdKey] = request.MonthlyChargeId.ToString() },
            ExpiresAt = clock.GetUtcNow().UtcDateTime.Add(SessionLifetime),
            SuccessUrl = request.SuccessUrl,
            CancelUrl = request.CancelUrl,
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = _options.Currency,
                        UnitAmount = ToMinorUnits(request.Amount),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = request.Description
                        }
                    }
                }
            ]
        };

        var session = await CallStripeAsync(() => CreateSessionService().CreateAsync(createOptions, cancellationToken: ct));

        return new StripeCheckoutSession(session.Id, session.Url);
    }

    public async Task<StripeSessionInfo> GetSessionAsync(string sessionId, CancellationToken ct)
    {
        var session = await CallStripeAsync(() => CreateSessionService().GetAsync(sessionId, cancellationToken: ct));

        return ToInfo(session);
    }

    public StripeSessionInfo? ReadPaidSessionFromWebhook(string json, string? signatureHeader)
    {
        if (string.IsNullOrWhiteSpace(_options.WebhookSecret))
            throw new StudentHotelBusinessRuleException("payments.webhook_not_configured", "Stripe webhook secret is not set.");

        Event stripeEvent;
        try
        {
            // Checks the signature with the webhook secret. A different API version of the
            // event is fine: only a few stable fields of the session are read.
            stripeEvent = EventUtility.ConstructEvent(json, signatureHeader, _options.WebhookSecret,
                throwOnApiVersionMismatch: false);
        }
        catch (StripeException ex)
        {
            logger.LogWarning(ex, "Stripe webhook with an invalid signature was rejected.");
            throw new StudentHotelBusinessRuleException("payments.webhook_invalid", "Invalid Stripe signature.");
        }

        // Card payments are paid at once (completed); some other methods are paid later (async_payment_succeeded)
        if (stripeEvent.Type is not (EventTypes.CheckoutSessionCompleted or EventTypes.CheckoutSessionAsyncPaymentSucceeded))
            return null;

        if (stripeEvent.Data.Object is not Session session)
            return null;

        var info = ToInfo(session);
        return info.IsPaid && info.MonthlyChargeId is not null ? info : null;
    }

    private SessionService CreateSessionService()
    {
        if (!IsConfigured)
            throw new StudentHotelBusinessRuleException("payments.not_configured", "Online payment is not set up yet.");

        return new SessionService(new StripeClient(_options.SecretKey));
    }

    /// <summary>Stripe errors (wrong key, unknown session...) become one business-rule error with a code.</summary>
    private async Task<Session> CallStripeAsync(Func<Task<Session>> call)
    {
        try
        {
            return await call();
        }
        catch (StripeException ex)
        {
            logger.LogError(ex, "Stripe request failed: {StripeError}", ex.StripeError?.Message);
            throw new StudentHotelBusinessRuleException("payments.stripe_error",
                "The payment service is not available. Please try again later.", ex);
        }
    }

    private static StripeSessionInfo ToInfo(Session session)
    {
        int? chargeId = session.Metadata is not null
                        && session.Metadata.TryGetValue(ChargeIdKey, out var raw)
                        && int.TryParse(raw, out var id)
            ? id
            : null;

        return new StripeSessionInfo(
            SessionId: session.Id,
            IsPaid: session.PaymentStatus == "paid",
            MonthlyChargeId: chargeId,
            AmountPaid: FromMinorUnits(session.AmountTotal ?? 0),
            PaymentIntentId: session.PaymentIntentId);
    }

    // Stripe counts money in the smallest unit (1 KM = 100 feninga)
    private static long ToMinorUnits(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
    private static decimal FromMinorUnits(long amount) => amount / 100m;
}
