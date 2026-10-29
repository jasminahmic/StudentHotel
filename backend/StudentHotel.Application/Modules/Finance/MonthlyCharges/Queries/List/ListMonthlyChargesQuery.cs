namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.List;

/// <summary>
/// Paged list of monthly charges for reception and admin. A filter that is null is not applied.
/// </summary>
public sealed class ListMonthlyChargesQuery : BasePagedQuery<ListMonthlyChargesQueryDto>
{
    /// <summary>Part of the student's name or e-mail, or of the room number.</summary>
    public string? Search { get; init; }
    public int? Year { get; init; }
    public int? Month { get; init; }
    public ChargeStatus? Status { get; init; }

    /// <summary>true = only unpaid charges whose due date has passed.</summary>
    public bool? Overdue { get; init; }
}
