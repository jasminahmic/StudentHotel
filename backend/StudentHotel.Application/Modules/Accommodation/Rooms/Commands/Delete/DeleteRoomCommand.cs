namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Delete;

public class DeleteRoomCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
