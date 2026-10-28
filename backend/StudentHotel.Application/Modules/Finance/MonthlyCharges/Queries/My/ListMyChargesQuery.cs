namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.My;

/// <summary>
/// Paged list of the logged-in student's own charges ("My charges").
/// </summary>
public sealed class ListMyChargesQuery : BasePagedQuery<ListMyChargesQueryDto>
{
    public ChargeStatus? Status { get; init; }
}
