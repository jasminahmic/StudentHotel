namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.GetById;

public class GetContractByIdQueryDto
{
    public required int Id { get; init; }
    public required int StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required int RoomId { get; init; }
    public required string RoomNumber { get; init; }
    public required int Floor { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly PlannedEndDate { get; init; }
    public required ContractStatus Status { get; init; }
    public string? Note { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? EndNote { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
