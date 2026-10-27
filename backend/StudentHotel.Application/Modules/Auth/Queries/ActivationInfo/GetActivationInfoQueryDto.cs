namespace StudentHotel.Application.Modules.Auth.Queries.ActivationInfo;

public sealed class GetActivationInfoQueryDto
{
    public required string Firstname { get; init; }
    public required string Email { get; init; }
}
