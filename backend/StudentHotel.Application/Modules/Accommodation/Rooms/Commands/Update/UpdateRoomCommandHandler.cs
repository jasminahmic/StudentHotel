namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Update;

public sealed class UpdateRoomCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateRoomCommand, Unit>
{
    public async Task<Unit> Handle(UpdateRoomCommand request, CancellationToken ct)
    {
        var entity = await ctx.Rooms
            .Where(x => x.Id == request.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new StudentHotelNotFoundException($"Room (ID={request.Id}) not found.");

        var roomNumber = request.RoomNumber.Trim().ToUpperInvariant();

        // Same number is allowed only for this room itself
        bool exists = await ctx.Rooms
            .AnyAsync(x => x.Id != request.Id && x.RoomNumber == roomNumber, ct);

        if (exists)
        {
            throw new StudentHotelConflictException($"Room number {roomNumber} already exists.");
        }

        // Fewer beds than students living in the room is not possible
        int occupiedBeds = await ctx.Contracts
            .CountAsync(x => x.RoomId == entity.Id && x.Status == ContractStatus.Active, ct);

        if (request.Capacity < occupiedBeds)
        {
            throw new StudentHotelBusinessRuleException(
                "rooms.capacity_below_occupied",
                $"{occupiedBeds} students live in this room, so it needs at least {occupiedBeds} beds.");
        }

        entity.RoomNumber = roomNumber;
        entity.Floor = request.Floor;
        entity.Capacity = request.Capacity;
        entity.HasPrivateBathroom = request.HasPrivateBathroom;
        entity.IsActive = request.IsActive;
        entity.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
