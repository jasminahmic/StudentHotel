namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Update;

/// <summary>
/// Changes the category and reason of an active entry. The student cannot be changed:
/// a wrong student means the entry is deleted and added again.
/// </summary>
public sealed class UpdateBlacklistEntryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public BlacklistCategory Category { get; set; }
    public required string Reason { get; set; }
}
