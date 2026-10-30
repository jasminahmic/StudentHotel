namespace StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;

/// <summary>
/// "Has this student paid for this month?" - used by the kitchen (Member 3) before a meal
/// is given out. Year and Month are optional; without them the current month is checked.
/// </summary>
public sealed class IsStudentPaidQuery : IRequest<IsStudentPaidQueryDto>
{
    public int StudentId { get; init; }
    public int? Year { get; init; }
    public int? Month { get; init; }
}
