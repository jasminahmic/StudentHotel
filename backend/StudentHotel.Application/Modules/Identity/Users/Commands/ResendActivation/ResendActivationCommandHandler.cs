using Microsoft.Extensions.Logging;
using StudentHotel.Application.Modules.Identity.Users.Activation;

namespace StudentHotel.Application.Modules.Identity.Users.Commands.ResendActivation;

public class ResendActivationCommandHandler(
    IAppDbContext ctx,
    UserActivationMailer activationMailer,
    ILogger<ResendActivationCommandHandler> logger)
    : IRequestHandler<ResendActivationCommand, Unit>
{
    public async Task<Unit> Handle(ResendActivationCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (user is null)
            throw new StudentHotelNotFoundException($"User (ID={request.Id}) not found.");

        if (user.ActivatedAtUtc is not null)
            throw new StudentHotelBusinessRuleException("users.already_activated", "This account is already activated.");

        var rawToken = activationMailer.IssueToken(user);
        await ctx.SaveChangesAsync(ct);

        try
        {
            await activationMailer.SendAsync(user, rawToken, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Activation e-mail for user {UserId} could not be sent.", user.Id);
            throw new StudentHotelBusinessRuleException("users.email_failed", "The activation e-mail could not be sent.", ex);
        }

        return Unit.Value;
    }
}
