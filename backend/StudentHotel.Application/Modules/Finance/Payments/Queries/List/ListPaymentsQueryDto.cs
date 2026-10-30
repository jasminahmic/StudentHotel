namespace StudentHotel.Application.Modules.Finance.Payments.Queries.List;

public sealed class ListPaymentsQueryDto
{
    public required int Id { get; init; }
    public required int MonthlyChargeId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required string RoomNumber { get; init; }

    /// <summary>Month of the charge that was paid.</summary>
    public required int Year { get; init; }
    public required int Month { get; init; }

    public required decimal Amount { get; init; }
    public required PaymentMethod Method { get; init; }
    public required DateTime PaidAtUtc { get; init; }

    /// <summary>Stripe PaymentIntent id (pi_...) for Stripe payments.</summary>
    public string? StripePaymentIntentId { get; init; }

    /// <summary>Receptionist who recorded a cash payment.</summary>
    public string? RecordedByName { get; init; }
    public string? Note { get; init; }
}
