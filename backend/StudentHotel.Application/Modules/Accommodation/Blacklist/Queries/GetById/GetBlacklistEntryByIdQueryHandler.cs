namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.GetById;

public class GetBlacklistEntryByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetBlacklistEntryByIdQuery, GetBlacklistEntryByIdQueryDto>
{
    public async Task<GetBlacklistEntryByIdQueryDto> Handle(GetBlacklistEntryByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.BlacklistEntries
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetBlacklistEntryByIdQueryDto
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.Firstname + " " + x.Student.Lastname,
                StudentEmail = x.Student.Email,
                Category = x.Category,
                Reason = x.Reason,
                AddedAtUtc = x.CreatedAtUtc,
                IsActive = x.LiftedAtUtc == null
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new StudentHotelNotFoundException($"Blacklist entry (ID={request.Id}) not found.");

        return dto;
    }
}
