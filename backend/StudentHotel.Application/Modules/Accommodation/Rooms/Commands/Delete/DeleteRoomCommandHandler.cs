namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Delete;

public class DeleteRoomCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteRoomCommand, Unit>
{
    public async Task<Unit> Handle(DeleteRoomCommand request, CancellationToken ct)
    {
        var room = await ctx.Rooms
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (room is null)
            throw new StudentHotelNotFoundException($"Room (ID={request.Id}) not found.");

        bool hasStudents = await ctx.Contracts
            .AnyAsync(x => x.RoomId == room.Id && x.Status == ContractStatus.Active, ct);

        if (hasStudents)
            throw new StudentHotelBusinessRuleException("rooms.has_students", $"Room {room.RoomNumber} has students living in it.");

        // Soft delete: DatabaseContext sets IsDeleted = true instead of removing the row
        ctx.Rooms.Remove(room);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
