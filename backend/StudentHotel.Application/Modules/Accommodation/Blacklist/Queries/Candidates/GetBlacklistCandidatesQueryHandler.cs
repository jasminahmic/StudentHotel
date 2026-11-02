namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.Candidates;

public sealed class GetBlacklistCandidatesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetBlacklistCandidatesQuery, List<GetBlacklistCandidatesQueryDto>>
{
    public async Task<List<GetBlacklistCandidatesQueryDto>> Handle(
        GetBlacklistCandidatesQuery request, CancellationToken ct)
    {
        // A blocked account or a student who lives here now can still be blacklisted
        var q = ctx.Users
            .AsNoTracking()
            .Where(x => x.IsStudent)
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
            .Take(GetBlacklistCandidatesQuery.MaxResults)
            .Select(x => new GetBlacklistCandidatesQueryDto
            {
                Id = x.Id,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Email = x.Email
            })
            .ToListAsync(ct);
    }
}
