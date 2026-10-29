namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.MySummary;

public sealed class GetMyChargesSummaryQueryDto
{
    public required int UnpaidCount { get; init; }
    public required decimal UnpaidTotal { get; init; }
    public required int OverdueCount { get; init; }
}
