namespace StudentHotel.Domain.Entities.Finance;

/// <summary>
/// How a monthly charge was paid.
/// </summary>
public enum PaymentMethod
{
    /// <summary>The student paid online with a card (Stripe Checkout).</summary>
    Stripe = 1,

    /// <summary>Exceptional cash payment, recorded by reception ("mark as paid").</summary>
    Cash = 2
}
