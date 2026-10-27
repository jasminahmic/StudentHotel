namespace StudentHotel.Application.Modules.Identity.Users.Queries.List;

/// <summary>
/// Paged list of users with 3 optional filters. A filter that is null is not applied.
/// </summary>
public sealed class ListUsersQuery : BasePagedQuery<ListUsersQueryDto>
{
    /// <summary>Part of the first name, last name or e-mail.</summary>
    public string? Search { get; init; }
    public UserRole? Role { get; init; }
    public UserStatus? Status { get; init; }
}
