namespace StudentHotel.Application.Modules.Finance.Payments.Queries.List;

/// <summary>
/// Paged, read-only list of payments for reception and admin. A filter that is null is not applied.
/// </summary>
public sealed class ListPaymentsQuery : BasePagedQuery<ListPaymentsQueryDto>
{
    /// <summary>Part of the student's name or e-mail, or of the room number.</summary>
    public string? Search { get; init; }
    public PaymentMethod? Method { get; init; }

    /// <summary>Paid on or after this day.</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Paid on or before this day.</summary>
    public DateOnly? DateTo { get; init; }
}
