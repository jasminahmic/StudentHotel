namespace StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;

/// <summary>
/// Moves a student into a room: creates an active contract that takes one bed.
/// </summary>
public class MoveInCommand : IRequest<int>
{
    public int StudentId { get; set; }
    public int RoomId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly PlannedEndDate { get; set; }
    public string? Note { get; set; }
}
