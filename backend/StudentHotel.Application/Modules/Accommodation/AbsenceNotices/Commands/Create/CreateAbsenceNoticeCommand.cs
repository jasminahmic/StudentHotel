namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.Create;

/// <summary>
/// The logged-in student reports when they leave and when they return.
/// The student comes from the token, never from the request.
/// </summary>
public class CreateAbsenceNoticeCommand : IRequest<int>
{
    public DateOnly LeaveDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public string? Note { get; set; }
}
