namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Create;

public class CreateBlacklistEntryCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateBlacklistEntryCommand, int>
{
    public async Task<int> Handle(CreateBlacklistEntryCommand request, CancellationToken ct)
    {
        // 1) The user exists and is a student (a blocked account can still be blacklisted)
        var student = await ctx.Users
            .AsNoTracking()
            .Where(x => x.Id == request.StudentId)
            .Select(x => new { x.Id, x.IsStudent })
            .FirstOrDefaultAsync(ct);

        if (student is null)
            throw new StudentHotelNotFoundException($"Student (ID={request.StudentId}) not found.");

        if (!student.IsStudent)
            throw new StudentHotelBusinessRuleException("blacklist.not_student", "Only a user with the student role can be blacklisted.");

        // 2) One active entry per student; a lifted entry does not count
        bool alreadyListed = await ctx.BlacklistEntries
            .AnyAsync(x => x.StudentId == student.Id && x.LiftedAtUtc == null, ct);

        if (alreadyListed)
            throw new StudentHotelBusinessRuleException("blacklist.already_listed", "This student is already on the blacklist.");

        var entry = new BlacklistEntryEntity
        {
            StudentId = student.Id,
            Category = request.Category,
            Reason = request.Reason.Trim(),
            AddedByUserId = currentUser.UserId
        };

        ctx.BlacklistEntries.Add(entry);
        await ctx.SaveChangesAsync(ct);

        return entry.Id;
    }
}
