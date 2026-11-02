namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Delete;

public class DeleteBlacklistEntryCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteBlacklistEntryCommand, Unit>
{
    public async Task<Unit> Handle(DeleteBlacklistEntryCommand request, CancellationToken ct)
    {
        var entry = await ctx.BlacklistEntries
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entry is null)
            throw new StudentHotelNotFoundException($"Blacklist entry (ID={request.Id}) not found.");

        // Soft delete: DatabaseContext sets IsDeleted = true instead of removing the row
        ctx.BlacklistEntries.Remove(entry);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
