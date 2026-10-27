namespace StudentHotel.Application.Modules.Identity.Users.Queries.List;

public sealed class ListUsersQueryDto
{
    public required int Id { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required string Email { get; init; }
    /// <summary>null only for the template's demo users that have no role.</summary>
    public required UserRole? Role { get; init; }
    public required UserStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
