namespace StudentHotel.Application.Modules.Finance.Payments.Queries.Summary;

/// <summary>
/// Paid and unpaid charges of the current month, for the top of the payments page
/// (reception and admin: "who has not paid this month?").
/// </summary>
public sealed class GetPaymentsSummaryQuery : IRequest<GetPaymentsSummaryQueryDto>
{
}
