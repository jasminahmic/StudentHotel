namespace StudentHotel.Application.Modules.Auth.Queries.ActivationInfo;

/// <summary>
/// The activation page asks first whether the link is still valid,
/// so the user does not type a password for an expired link.
/// </summary>
public sealed class GetActivationInfoQuery : IRequest<GetActivationInfoQueryDto>
{
    public required string Token { get; init; }
}
