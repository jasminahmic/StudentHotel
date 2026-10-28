using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.List;

public sealed class ListRoomsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListRoomsQuery, PageResult<ListRoomsQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<RoomEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["roomNumber"] = x => x.RoomNumber,
            ["floor"] = x => x.Floor,
            ["capacity"] = x => x.Capacity,
            ["hasPrivateBathroom"] = x => x.HasPrivateBathroom,
            ["isActive"] = x => x.IsActive,
            ["freeBeds"] = x => x.Capacity - x.Contracts.Count(c => c.Status == ContractStatus.Active),
        };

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

        // Taken beds = active contracts (EF turns the Count into a SQL sub-query)
        q = request.Occupancy switch
        {
            RoomOccupancy.HasFreeBed => q.Where(x => x.Contracts.Count(c => c.Status == ContractStatus.Active) < x.Capacity),
            RoomOccupancy.Full => q.Where(x => x.Contracts.Count(c => c.Status == ContractStatus.Active) >= x.Capacity),
            RoomOccupancy.Empty => q.Where(x => !x.Contracts.Any(c => c.Status == ContractStatus.Active)),
            _ => q
        };

        // Room number is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "floor")
            .ThenBy(x => x.RoomNumber)
            .Select(x => new ListRoomsQueryDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                Floor = x.Floor,
                Capacity = x.Capacity,
                OccupiedBeds = x.Contracts.Count(c => c.Status == ContractStatus.Active),
                HasPrivateBathroom = x.HasPrivateBathroom,
                IsActive = x.IsActive
            });

        return await PageResult<ListRoomsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
