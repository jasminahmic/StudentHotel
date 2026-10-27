namespace StudentHotel.Application.Modules.Auth.Commands.Activate;

/// <summary>
/// The user opens the link from the activation e-mail and sets a password.
/// </summary>
public sealed class ActivateAccountCommand : IRequest<Unit>
{
    public required string Token { get; init; }
    public required string Password { get; init; }
}
