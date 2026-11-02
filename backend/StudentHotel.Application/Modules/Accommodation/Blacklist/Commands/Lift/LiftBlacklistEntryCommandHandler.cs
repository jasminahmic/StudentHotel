namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Lift;

public sealed class LiftBlacklistEntryCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<LiftBlacklistEntryCommand, Unit>
{
    public async Task<Unit> Handle(LiftBlacklistEntryCommand request, CancellationToken ct)
    {
        var entry = await ctx.BlacklistEntries
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entry is null)
            throw new StudentHotelNotFoundException($"Blacklist entry (ID={request.Id}) not found.");

        if (entry.LiftedAtUtc is not null)
            throw new StudentHotelBusinessRuleException("blacklist.already_lifted", "This entry has already been lifted.");

        entry.LiftedAtUtc = clock.GetUtcNow().UtcDateTime;
        entry.LiftedByUserId = currentUser.UserId;
        entry.LiftNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
