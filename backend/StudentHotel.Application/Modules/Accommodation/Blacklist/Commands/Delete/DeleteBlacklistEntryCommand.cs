namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Delete;

/// <summary>
/// Removes an entry that was added by mistake (admin only).
/// A real "the student may come back" is a lift, which keeps the history.
/// </summary>
public class DeleteBlacklistEntryCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
