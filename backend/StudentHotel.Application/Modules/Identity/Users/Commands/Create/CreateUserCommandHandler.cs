using Microsoft.Extensions.Logging;
using StudentHotel.Application.Modules.Identity.Users.Activation;

namespace StudentHotel.Application.Modules.Identity.Users.Commands.Create;

public class CreateUserCommandHandler(
    IAppDbContext ctx,
    UserActivationMailer activationMailer,
    ILogger<CreateUserCommandHandler> logger)
    : IRequestHandler<CreateUserCommand, CreateUserCommandDto>
{
    public async Task<CreateUserCommandDto> Handle(CreateUserCommand request, CancellationToken ct)
    {
        // E-mails are stored trimmed and in lower case, so "Ana@X.com" and "ana@x.com" are the same user
        var email = request.Email.Trim().ToLowerInvariant();

        bool exists = await ctx.Users
            .AnyAsync(x => x.Email == email, ct);

        if (exists)
        {
            throw new StudentHotelConflictException($"E-mail {email} is already used by another user.");
        }

        var user = new StudentHotelUserEntity
        {
            Firstname = request.Firstname.Trim(),
            Lastname = request.Lastname.Trim(),
            Email = email,
            PasswordHash = string.Empty, // set by the user on activation
            IsEnabled = request.IsEnabled
        };
        user.SetRole(request.Role!.Value); // the validator checks that a role is given

        var rawToken = activationMailer.IssueToken(user);

        ctx.Users.Add(user);
        await ctx.SaveChangesAsync(ct);

        // The user is saved first. If the e-mail fails, the user still exists
        // and the admin can send the e-mail again from the list.
        bool emailSent = true;
        try
        {
            await activationMailer.SendAsync(user, rawToken, ct);
        }
        catch (Exception ex)
        {
            emailSent = false;
            logger.LogWarning(ex, "Activation e-mail for user {UserId} could not be sent.", user.Id);
        }

        return new CreateUserCommandDto
        {
            Id = user.Id,
            ActivationEmailSent = emailSent
        };
    }
}
