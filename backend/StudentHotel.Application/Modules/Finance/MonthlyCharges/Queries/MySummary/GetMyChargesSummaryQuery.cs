namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.MySummary;

/// <summary>
/// What the logged-in student still owes (all unpaid charges, not just one page).
/// </summary>
public sealed class GetMyChargesSummaryQuery : IRequest<GetMyChargesSummaryQueryDto>
{
}
