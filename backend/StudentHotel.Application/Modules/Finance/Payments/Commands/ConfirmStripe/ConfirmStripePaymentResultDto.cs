namespace StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;

public sealed class ConfirmStripePaymentResultDto
{
    public required int MonthlyChargeId { get; init; }
    public required int Year { get; init; }
    public required int Month { get; init; }
    public required decimal Amount { get; init; }

    /// <summary>false = the student left Stripe's page without paying.</summary>
    public required bool IsPaid { get; init; }
}
