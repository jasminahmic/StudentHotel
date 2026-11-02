namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.List;

public sealed class ListBlacklistEntriesQueryDto
{
    public required int Id { get; init; }
    public required int StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentEmail { get; init; }

    /// <summary>Room the student lives in now, or null. A blacklisted student is not moved out automatically.</summary>
    public string? CurrentRoomNumber { get; init; }

    public required BlacklistCategory Category { get; init; }
    public required string Reason { get; init; }
    public required DateTime AddedAtUtc { get; init; }
    public string? AddedByName { get; init; }

    /// <summary>true = the entry blocks move-in.</summary>
    public required bool IsActive { get; init; }
    public DateTime? LiftedAtUtc { get; init; }
    public string? LiftedByName { get; init; }
    public string? LiftNote { get; init; }
}
