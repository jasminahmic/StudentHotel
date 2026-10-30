using System.ComponentModel.DataAnnotations;

namespace StudentHotel.Shared.Options;

/// <summary>
/// Typed Stripe settings from the "Stripe" section (story #11, test mode).
/// The keys are secrets: keep them out of appsettings.json and set them with user-secrets
/// (in backend/StudentHotel.API: dotnet user-secrets set "Stripe:SecretKey" "sk_test_...").
/// Without a SecretKey the app still runs; only the "Pay" button returns an error.
/// </summary>
public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    /// <summary>Secret API key from the Stripe dashboard (test mode: sk_test_...).</summary>
    public string? SecretKey { get; init; }

    /// <summary>
    /// Signing secret of the webhook (whsec_...). Optional: without it the payment is
    /// still saved when the student comes back to the app after paying.
    /// </summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Three-letter ISO currency code in lower case; "bam" = convertible mark (KM).</summary>
    [Required, StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = "bam";

    /// <summary>Address of the Angular app; Stripe sends the student back there after paying.</summary>
    [Required, Url]
    public string ReturnBaseUrl { get; init; } = default!;
}
