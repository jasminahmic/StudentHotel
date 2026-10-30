using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Finance;

/// <summary>
/// One payment of a monthly charge (story #11). Students pay online with Stripe;
/// reception can record an exceptional cash payment. Every payment is kept in the
/// database, so reception and admin can see who paid what, when and how.
/// </summary>
public class PaymentEntity : BaseEntity
{
    /// <summary>
    /// The monthly charge this payment pays.
    /// </summary>
    public int MonthlyChargeId { get; set; }
    public MonthlyChargeEntity MonthlyCharge { get; set; } = null!;

    /// <summary>
    /// Amount that was paid (KM).
    /// </summary>
    public decimal Amount { get; set; }

    public PaymentMethod Method { get; set; }

    /// <summary>
    /// When the money was received.
    /// </summary>
    public DateTime PaidAtUtc { get; set; }

    /// <summary>
    /// Stripe Checkout Session id (cs_...). Unique, so the same Stripe payment
    /// is never saved twice (the return page and the webhook both report it). Null for cash.
    /// </summary>
    public string? StripeSessionId { get; set; }

    /// <summary>
    /// Stripe PaymentIntent id (pi_...), the reference to find the payment in the Stripe dashboard. Null for cash.
    /// </summary>
    public string? StripePaymentIntentId { get; set; }

    /// <summary>
    /// The receptionist who recorded a cash payment. Null for Stripe payments.
    /// </summary>
    public int? RecordedByUserId { get; set; }
    public StudentHotelUserEntity? RecordedByUser { get; set; }

    /// <summary>
    /// Receptionist's note for a cash payment, e.g. the receipt number. (optional)
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// A payment made online with Stripe Checkout.
    /// </summary>
    public static PaymentEntity FromStripe(
        int monthlyChargeId, decimal amount, string sessionId, string? paymentIntentId, DateTime paidAtUtc) =>
        new()
        {
            MonthlyChargeId = monthlyChargeId,
            Amount = amount,
            Method = PaymentMethod.Stripe,
            PaidAtUtc = paidAtUtc,
            StripeSessionId = sessionId,
            StripePaymentIntentId = paymentIntentId
        };

    /// <summary>
    /// A cash payment recorded by reception.
    /// </summary>
    public static PaymentEntity Cash(
        int monthlyChargeId, decimal amount, int? recordedByUserId, string? note, DateTime paidAtUtc) =>
        new()
        {
            MonthlyChargeId = monthlyChargeId,
            Amount = amount,
            Method = PaymentMethod.Cash,
            PaidAtUtc = paidAtUtc,
            RecordedByUserId = recordedByUserId,
            Note = note
        };

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        /// <summary>Stripe ids are short (about 70 characters); 255 leaves room.</summary>
        public const int StripeIdMaxLength = 255;

        public const int NoteMaxLength = 300;
    }
}
