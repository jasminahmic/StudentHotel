namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.Details;

public class GetRoomDetailsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetRoomDetailsQuery, GetRoomDetailsQueryDto>
{
    public async Task<GetRoomDetailsQueryDto> Handle(GetRoomDetailsQuery request, CancellationToken ct)
    {
        // One query: EF loads the room and both contract lists together
        var dto = await ctx.Rooms
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetRoomDetailsQueryDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                Floor = x.Floor,
                Capacity = x.Capacity,
                HasPrivateBathroom = x.HasPrivateBathroom,
                IsActive = x.IsActive,
                Note = x.Note,
                Residents = x.Contracts
                    .Where(c => c.Status == ContractStatus.Active)
                    .OrderBy(c => c.StartDate)
                    .ThenBy(c => c.Id)
                    .Select(c => new RoomResidentDto
                    {
                        ContractId = c.Id,
                        StudentId = c.StudentId,
                        StudentName = c.Student.Firstname + " " + c.Student.Lastname,
                        StudentEmail = c.Student.Email,
                        StartDate = c.StartDate,
                        PlannedEndDate = c.PlannedEndDate,
                        Note = c.Note
                    })
                    .ToList(),
                PastContracts = x.Contracts
                    .Where(c => c.Status == ContractStatus.Ended)
                    .OrderByDescending(c => c.EndDate)
                    .ThenByDescending(c => c.Id)
                    .Take(GetRoomDetailsQuery.MaxPastContracts)
                    .Select(c => new RoomPastContractDto
                    {
                        ContractId = c.Id,
                        StudentName = c.Student.Firstname + " " + c.Student.Lastname,
                        StudentEmail = c.Student.Email,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        EndNote = c.EndNote
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
        {
            throw new StudentHotelNotFoundException($"Room with Id {request.Id} not found.");
        }

        return dto;
    }
}
