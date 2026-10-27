namespace StudentHotel.Application.Modules.Identity.Users.Commands.ResendActivation;

/// <summary>
/// New activation link for a user who has not activated the account yet
/// (e.g. the e-mail got lost or the link expired). The old link stops working.
/// </summary>
public class ResendActivationCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
