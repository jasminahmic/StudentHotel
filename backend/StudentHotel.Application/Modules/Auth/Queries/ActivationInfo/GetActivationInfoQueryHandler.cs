using StudentHotel.Application.Modules.Identity.Users.Activation;

namespace StudentHotel.Application.Modules.Auth.Queries.ActivationInfo;

public sealed class GetActivationInfoQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<GetActivationInfoQuery, GetActivationInfoQueryDto>
{
    public async Task<GetActivationInfoQueryDto> Handle(GetActivationInfoQuery request, CancellationToken ct)
    {
        var tokenHash = UserActivationMailer.HashToken(request.Token);
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var dto = await ctx.Users
            .AsNoTracking()
            .Where(x => x.ActivationTokenHash == tokenHash
                     && x.ActivatedAtUtc == null
                     && x.ActivationTokenExpiresAtUtc > nowUtc)
            .Select(x => new GetActivationInfoQueryDto
            {
                Firstname = x.Firstname,
                Email = x.Email
            })
            .FirstOrDefaultAsync(ct);

        // Same answer for unknown, used and expired links
        if (dto is null)
            throw new StudentHotelNotFoundException("The activation link is invalid or has expired.");

        return dto;
    }
}
