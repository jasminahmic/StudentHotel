namespace StudentHotel.Application.Modules.Identity.Users.Commands.Create;

public class CreateUserCommandDto
{
    public required int Id { get; init; }

    /// <summary>
    /// false = the user was saved, but the e-mail could not be sent
    /// (the admin can use "resend activation e-mail").
    /// </summary>
    public required bool ActivationEmailSent { get; init; }
}
