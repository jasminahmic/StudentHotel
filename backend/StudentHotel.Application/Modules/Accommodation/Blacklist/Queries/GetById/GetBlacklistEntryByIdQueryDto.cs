namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.GetById;

public class GetBlacklistEntryByIdQueryDto
{
    public required int Id { get; init; }
    public required int StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }
    public required BlacklistCategory Category { get; init; }
    public required string Reason { get; init; }
    public required DateTime AddedAtUtc { get; init; }
    public required bool IsActive { get; init; }
}
