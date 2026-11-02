namespace StudentHotel.Application.Modules.Auth.Commands.ChangePassword;

/// <summary>
/// The logged-in user (any role) changes their own password.
/// </summary>
public sealed class ChangePasswordCommand : IRequest<Unit>
{
    public required string CurrentPassword { get; init; }
    public required string NewPassword { get; init; }

    /// <summary>
    /// Refresh token of this browser. It stays valid, so the user is not logged out here;
    /// all other sessions (other devices) are logged out.
    /// </summary>
    public string? RefreshToken { get; init; }
}
