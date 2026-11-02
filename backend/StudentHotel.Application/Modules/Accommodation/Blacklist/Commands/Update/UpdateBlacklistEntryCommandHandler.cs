namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Update;

public sealed class UpdateBlacklistEntryCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateBlacklistEntryCommand, Unit>
{
    public async Task<Unit> Handle(UpdateBlacklistEntryCommand request, CancellationToken ct)
    {
        var entry = await ctx.BlacklistEntries
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entry is null)
            throw new StudentHotelNotFoundException($"Blacklist entry (ID={request.Id}) not found.");

        // A lifted entry is history and stays as it was
        if (entry.LiftedAtUtc is not null)
            throw new StudentHotelBusinessRuleException("blacklist.already_lifted", "This entry has already been lifted.");

        entry.Category = request.Category;
        entry.Reason = request.Reason.Trim();

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
