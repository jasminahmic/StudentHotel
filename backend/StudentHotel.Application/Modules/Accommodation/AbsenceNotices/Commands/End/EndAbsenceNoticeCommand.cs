namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.End;

/// <summary>
/// The logged-in student ends one of their own notices: "I'm back" while away,
/// or "Cancel" before leaving.
/// </summary>
public class EndAbsenceNoticeCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
