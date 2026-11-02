namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.StudentsWithoutRoom;

public sealed class GetStudentsWithoutRoomQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetStudentsWithoutRoomQuery, List<GetStudentsWithoutRoomQueryDto>>
{
    public async Task<List<GetStudentsWithoutRoomQueryDto>> Handle(
        GetStudentsWithoutRoomQuery request, CancellationToken ct)
    {
        var q = ctx.Users
            .AsNoTracking()
            .Where(x => x.IsStudent && x.IsEnabled)
            .Where(x => !ctx.Contracts.Any(c => c.StudentId == x.Id && c.Status == ContractStatus.Active))
            // Blacklisted students cannot move in, so they are not offered (story #13)
            .Where(x => !ctx.BlacklistEntries.Any(b => b.StudentId == x.Id && b.LiftedAtUtc == null));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Firstname.ToLower().Contains(search)
                          || x.Lastname.ToLower().Contains(search)
                          || x.Email.Contains(search)); // e-mails are stored in lower case
        }

        return await q
            .OrderBy(x => x.Firstname)
            .ThenBy(x => x.Lastname)
            .ThenBy(x => x.Id)
            .Take(GetStudentsWithoutRoomQuery.MaxResults)
            .Select(x => new GetStudentsWithoutRoomQueryDto
            {
                Id = x.Id,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Email = x.Email
            })
            .ToListAsync(ct);
    }
}
