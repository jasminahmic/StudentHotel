namespace StudentHotel.Application.Modules.Finance.Payments.Queries.Summary;

public sealed class GetPaymentsSummaryQueryDto
{
    /// <summary>The current month.</summary>
    public required int Year { get; init; }
    public required int Month { get; init; }

    public required int PaidCount { get; init; }
    public required decimal PaidTotal { get; init; }

    public required int UnpaidCount { get; init; }
    public required decimal UnpaidTotal { get; init; }

    /// <summary>Unpaid charges whose due date has passed.</summary>
    public required int OverdueCount { get; init; }
}
