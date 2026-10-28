namespace StudentHotel.Application.Modules.Identity.Users.Commands.Update;

public sealed class UpdateUserCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateUserCommand, Unit>
{
    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var entity = await ctx.Users
            .Where(x => x.Id == request.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new StudentHotelNotFoundException($"User (ID={request.Id}) not found.");

        var role = request.Role!.Value; // the validator checks that a role is given

        // The admin must not lock themselves out
        if (entity.Id == currentUser.UserId)
        {
            if (!request.IsEnabled)
                throw new StudentHotelBusinessRuleException("users.self_disable", "You cannot disable your own account.");

            if (role != UserRole.Admin)
                throw new StudentHotelBusinessRuleException("users.self_role", "You cannot remove the admin role from yourself.");
        }

        // A student who lives in a room keeps the student role until they move out
        if (entity.IsStudent && role != UserRole.Student)
        {
            bool hasActiveContract = await ctx.Contracts
                .AnyAsync(x => x.StudentId == entity.Id && x.Status == ContractStatus.Active, ct);

            if (hasActiveContract)
                throw new StudentHotelBusinessRuleException("users.has_contract", "This student lives in a room. Move them out first.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        // Same e-mail is allowed only for this user itself
        bool exists = await ctx.Users
            .AnyAsync(x => x.Id != request.Id && x.Email == email, ct);

        if (exists)
        {
            throw new StudentHotelConflictException($"E-mail {email} is already used by another user.");
        }

        // New role or blocked account -> log the user out everywhere
        bool mustLogOut = entity.GetRole() != role || (entity.IsEnabled && !request.IsEnabled);

        entity.Firstname = request.Firstname.Trim();
        entity.Lastname = request.Lastname.Trim();
        entity.Email = email;
        entity.SetRole(role);
        entity.IsEnabled = request.IsEnabled;

        if (mustLogOut)
        {
            await RevokeRefreshTokensAsync(entity.Id, ct);
            entity.TokenVersion++;
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }

    /// <summary>
    /// Without a valid refresh token the user has to log in again once the
    /// access token (15 min) expires, and then gets the new role in the JWT.
    /// </summary>
    private async Task RevokeRefreshTokensAsync(int userId, CancellationToken ct)
    {
        var tokens = await ctx.RefreshTokens
            .Where(x => x.UserId == userId && !x.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = DateTime.UtcNow;
        }
    }
}
