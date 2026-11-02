namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.Candidates;

public sealed class GetBlacklistCandidatesQueryDto
{
    public required int Id { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required string Email { get; init; }
}
