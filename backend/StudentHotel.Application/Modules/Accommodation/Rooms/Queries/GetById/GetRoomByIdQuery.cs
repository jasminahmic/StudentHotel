namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.GetById;

public class GetRoomByIdQuery : IRequest<GetRoomByIdQueryDto>
{
    public int Id { get; set; }
}
