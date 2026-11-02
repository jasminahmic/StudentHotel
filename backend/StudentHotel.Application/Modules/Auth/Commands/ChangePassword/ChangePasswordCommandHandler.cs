namespace StudentHotel.Application.Modules.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IPasswordHasher<StudentHotelUserEntity> hasher,
    IJwtTokenService jwt,
    TimeProvider timeProvider)
    : IRequestHandler<ChangePasswordCommand, Unit>
{
    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Id == currentUser.UserId && x.IsEnabled, ct)
            ?? throw new StudentHotelNotFoundException("User not found.");

        // The current password proves it is really the owner (e.g. not someone at an unlocked computer)
        var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (verify == PasswordVerificationResult.Failed)
            throw new StudentHotelBusinessRuleException("auth.wrong_password", "The current password is not correct.");

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);

        // Log out other devices: revoke their refresh tokens. This browser's token stays valid.
        // (Their access token still works until it expires - a few minutes at most.)
        var keepHash = string.IsNullOrWhiteSpace(request.RefreshToken)
            ? null
            : jwt.HashRefreshToken(request.RefreshToken);

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var otherSessions = await ctx.RefreshTokens
            .Where(x => x.UserId == user.Id && !x.IsRevoked && x.TokenHash != keepHash)
            .ToListAsync(ct);

        foreach (var token in otherSessions)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = nowUtc;
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
