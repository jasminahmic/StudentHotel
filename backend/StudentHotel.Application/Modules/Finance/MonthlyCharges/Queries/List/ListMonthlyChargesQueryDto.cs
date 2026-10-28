namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.List;

public sealed class ListMonthlyChargesQueryDto
{
    public required int Id { get; init; }
    public required int ContractId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required string RoomNumber { get; init; }
    public required int Year { get; init; }
    public required int Month { get; init; }
    public required decimal Amount { get; init; }
    public required DateOnly DueDate { get; init; }
    public required ChargeStatus Status { get; init; }
    public DateTime? PaidAtUtc { get; init; }

    /// <summary>Unpaid and the due date has passed.</summary>
    public required bool IsOverdue { get; init; }
}
