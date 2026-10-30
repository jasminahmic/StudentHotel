namespace StudentHotel.Application.Modules.Finance.Payments.Commands.MarkAsPaid;

/// <summary>
/// Reception only: records an exceptional cash payment for an unpaid charge.
/// Normally students pay online with Stripe.
/// </summary>
public sealed class MarkChargeAsPaidCommand : IRequest
{
    /// <summary>Set from the route (POST /Payments/charges/{id}/mark-paid).</summary>
    [JsonIgnore]
    public int MonthlyChargeId { get; set; }

    /// <summary>e.g. the receipt number. (optional)</summary>
    public string? Note { get; set; }
}
