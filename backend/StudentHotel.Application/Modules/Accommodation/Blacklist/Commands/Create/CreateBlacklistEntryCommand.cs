namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Create;

/// <summary>
/// Puts a student on the blacklist. The person who adds it comes from the token.
/// </summary>
public class CreateBlacklistEntryCommand : IRequest<int>
{
    public int StudentId { get; set; }
    public BlacklistCategory Category { get; set; }
    public required string Reason { get; set; }
}
