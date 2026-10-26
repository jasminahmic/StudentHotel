namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.List;

public sealed class ListRoomsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListRoomsQuery, PageResult<ListRoomsQueryDto>>
{
    public async Task<PageResult<ListRoomsQueryDto>> Handle(
        ListRoomsQuery request, CancellationToken ct)
    {
        var q = ctx.Rooms.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpperInvariant();
            q = q.Where(x => x.RoomNumber.Contains(search));
        }

        if (request.Floor is not null)
            q = q.Where(x => x.Floor == request.Floor);

        if (request.Capacity is not null)
            q = q.Where(x => x.Capacity == request.Capacity);

        if (request.HasPrivateBathroom is not null)
            q = q.Where(x => x.HasPrivateBathroom == request.HasPrivateBathroom);

        if (request.IsActive is not null)
            q = q.Where(x => x.IsActive == request.IsActive);

        var projectedQuery = q
            .OrderBy(x => x.Floor)
            .ThenBy(x => x.RoomNumber)
            .Select(x => new ListRoomsQueryDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                Floor = x.Floor,
                Capacity = x.Capacity,
                HasPrivateBathroom = x.HasPrivateBathroom,
                IsActive = x.IsActive
            });

        return await PageResult<ListRoomsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
