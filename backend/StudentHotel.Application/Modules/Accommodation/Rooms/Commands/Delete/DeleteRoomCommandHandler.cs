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

        // todo (#8 move-in): do not allow deleting a room that has students living in it

        // Soft delete: DatabaseContext sets IsDeleted = true instead of removing the row
        ctx.Rooms.Remove(room);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
