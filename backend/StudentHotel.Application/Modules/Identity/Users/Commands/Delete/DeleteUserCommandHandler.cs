namespace StudentHotel.Application.Modules.Identity.Users.Commands.Delete;

public class DeleteUserCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteUserCommand, Unit>
{
    public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (user is null)
            throw new StudentHotelNotFoundException($"User (ID={request.Id}) not found.");

        if (user.Id == currentUser.UserId)
            throw new StudentHotelBusinessRuleException("users.self_delete", "You cannot delete your own account.");

        bool hasActiveContract = await ctx.Contracts
            .AnyAsync(x => x.StudentId == user.Id && x.Status == ContractStatus.Active, ct);

        if (hasActiveContract)
            throw new StudentHotelBusinessRuleException("users.has_contract", "This student lives in a room. Move them out first.");

        // Log the user out everywhere
        var tokens = await ctx.RefreshTokens
            .Where(x => x.UserId == user.Id && !x.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = DateTime.UtcNow;
        }

        // Soft delete: DatabaseContext sets IsDeleted = true instead of removing the row.
        // Deleted users are hidden by the global filter, so login and the activation link stop working.
        ctx.Users.Remove(user);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
