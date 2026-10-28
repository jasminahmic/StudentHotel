namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.FreeRooms;

public sealed class GetFreeRoomsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetFreeRoomsQuery, List<GetFreeRoomsQueryDto>>
{
    public async Task<List<GetFreeRoomsQueryDto>> Handle(GetFreeRoomsQuery request, CancellationToken ct)
    {
        // Free beds = capacity - active contracts (EF turns the Count into a SQL sub-query)
        return await ctx.Rooms
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => new GetFreeRoomsQueryDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                Floor = x.Floor,
                Capacity = x.Capacity,
                HasPrivateBathroom = x.HasPrivateBathroom,
                FreeBeds = x.Capacity - x.Contracts.Count(c => c.Status == ContractStatus.Active)
            })
            .Where(x => x.FreeBeds > 0)
            .OrderBy(x => x.Floor)
            .ThenBy(x => x.RoomNumber)
            .ToListAsync(ct);
    }
}
