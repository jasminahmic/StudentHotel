namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.GetById;

public class GetContractByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetContractByIdQuery, GetContractByIdQueryDto>
{
    public async Task<GetContractByIdQueryDto> Handle(GetContractByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Contracts
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetContractByIdQueryDto
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.Firstname + " " + x.Student.Lastname,
                StudentEmail = x.Student.Email,
                RoomId = x.RoomId,
                RoomNumber = x.Room.RoomNumber,
                Floor = x.Room.Floor,
                StartDate = x.StartDate,
                PlannedEndDate = x.PlannedEndDate,
                Status = x.Status,
                Note = x.Note,
                EndDate = x.EndDate,
                EndNote = x.EndNote,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
        {
            throw new StudentHotelNotFoundException($"Contract with Id {request.Id} not found.");
        }

        return dto;
    }
}
