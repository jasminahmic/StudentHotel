namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Update;

public sealed class UpdateRoomCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string RoomNumber { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public bool HasPrivateBathroom { get; set; }
    public bool IsActive { get; set; }
    public string? Note { get; set; }
}
