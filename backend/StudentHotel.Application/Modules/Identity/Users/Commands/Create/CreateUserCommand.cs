namespace StudentHotel.Application.Modules.Identity.Users.Commands.Create;

/// <summary>
/// The admin creates a user without a password. The user gets an activation e-mail
/// and sets the password from the link.
/// </summary>
public class CreateUserCommand : IRequest<CreateUserCommandDto>
{
    public required string Firstname { get; set; }
    public required string Lastname { get; set; }
    public required string Email { get; set; }
    public UserRole? Role { get; set; }
    public bool IsEnabled { get; set; } = true;
}
