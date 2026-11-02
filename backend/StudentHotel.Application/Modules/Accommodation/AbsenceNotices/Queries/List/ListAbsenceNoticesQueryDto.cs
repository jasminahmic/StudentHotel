namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.List;

public sealed class ListAbsenceNoticesQueryDto
{
    public required int Id { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required string RoomNumber { get; init; }
    public required int Floor { get; init; }
    public required DateOnly LeaveDate { get; init; }
    public required DateOnly ReturnDate { get; init; }
    public string? Note { get; init; }
    public required AbsenceStatus Status { get; init; }
}
