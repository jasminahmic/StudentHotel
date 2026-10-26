namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.RoomNumberExists;

public sealed class RoomNumberExistsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<RoomNumberExistsQuery, bool>
{
    public async Task<bool> Handle(RoomNumberExistsQuery request, CancellationToken ct)
    {
        var roomNumber = request.RoomNumber.Trim().ToUpperInvariant();

        return await ctx.Rooms
            .AnyAsync(x => x.RoomNumber == roomNumber
                        && (request.ExcludeId == null || x.Id != request.ExcludeId), ct);
    }
}
