namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Create;

public class CreateRoomCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateRoomCommand, int>
{
    public async Task<int> Handle(CreateRoomCommand request, CancellationToken ct)
    {
        // Room numbers are stored trimmed and in upper case ("2a " -> "2A")
        var roomNumber = request.RoomNumber.Trim().ToUpperInvariant();

        bool exists = await ctx.Rooms
            .AnyAsync(x => x.RoomNumber == roomNumber, ct);

        if (exists)
        {
            throw new StudentHotelConflictException($"Room number {roomNumber} already exists.");
        }

        var room = new RoomEntity
        {
            RoomNumber = roomNumber,
            Floor = request.Floor,
            Capacity = request.Capacity,
            HasPrivateBathroom = request.HasPrivateBathroom,
            IsActive = request.IsActive,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
        };

        ctx.Rooms.Add(room);
        await ctx.SaveChangesAsync(ct);

        return room.Id;
    }
}
