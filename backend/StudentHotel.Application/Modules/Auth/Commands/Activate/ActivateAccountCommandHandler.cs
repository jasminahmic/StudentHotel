using StudentHotel.Application.Modules.Identity.Users.Activation;

namespace StudentHotel.Application.Modules.Auth.Commands.Activate;

public sealed class ActivateAccountCommandHandler(
    IAppDbContext ctx,
    IPasswordHasher<StudentHotelUserEntity> hasher,
    TimeProvider timeProvider)
    : IRequestHandler<ActivateAccountCommand, Unit>
{
    public async Task<Unit> Handle(ActivateAccountCommand request, CancellationToken ct)
    {
        // Only the hash is in the database, so the token from the link is hashed the same way
        var tokenHash = UserActivationMailer.HashToken(request.Token);
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.ActivationTokenHash == tokenHash
                                   && x.ActivatedAtUtc == null
                                   && x.ActivationTokenExpiresAtUtc > nowUtc, ct);

        if (user is null)
            throw new StudentHotelConflictException("The activation link is invalid or has expired.");

        user.PasswordHash = hasher.HashPassword(user, request.Password);
        user.ActivatedAtUtc = nowUtc;

        // One-time link: after activation it cannot be used again
        user.ActivationTokenHash = null;
        user.ActivationTokenExpiresAtUtc = null;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
