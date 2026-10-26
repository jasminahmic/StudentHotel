namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.GetById;

public class GetRoomByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetRoomByIdQuery, GetRoomByIdQueryDto>
{
    public async Task<GetRoomByIdQueryDto> Handle(GetRoomByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Rooms
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetRoomByIdQueryDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                Floor = x.Floor,
                Capacity = x.Capacity,
                HasPrivateBathroom = x.HasPrivateBathroom,
                IsActive = x.IsActive,
                Note = x.Note
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
        {
            throw new StudentHotelNotFoundException($"Room with Id {request.Id} not found.");
        }

        return dto;
    }
}
