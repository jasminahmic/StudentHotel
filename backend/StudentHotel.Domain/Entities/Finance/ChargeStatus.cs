namespace StudentHotel.Domain.Entities.Finance;

/// <summary>
/// State of a monthly charge.
/// </summary>
public enum ChargeStatus
{
    /// <summary>The student still has to pay this month.</summary>
    Unpaid = 1,

    /// <summary>Paid online with Stripe (#11) or marked as paid by reception.</summary>
    Paid = 2
}
