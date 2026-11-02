namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Lift;

/// <summary>
/// Takes a student off the blacklist. The entry stays in the history;
/// from now on the student can move in again.
/// </summary>
public sealed class LiftBlacklistEntryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    /// <summary>Why the entry is lifted, e.g. "Debt paid in full." (optional)</summary>
    public string? Note { get; set; }
}
