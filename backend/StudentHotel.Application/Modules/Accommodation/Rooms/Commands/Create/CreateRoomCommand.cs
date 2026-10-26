namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Create;

public class CreateRoomCommand : IRequest<int>
{
    public required string RoomNumber { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public bool HasPrivateBathroom { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Note { get; set; }
}
