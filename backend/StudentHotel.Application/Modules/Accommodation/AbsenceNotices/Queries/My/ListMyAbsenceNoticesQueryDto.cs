namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.My;

public sealed class ListMyAbsenceNoticesQueryDto
{
    public required int Id { get; init; }
    public required string RoomNumber { get; init; }
    public required DateOnly LeaveDate { get; init; }
    public required DateOnly ReturnDate { get; init; }
    public string? Note { get; init; }
    public required AbsenceStatus Status { get; init; }
}
