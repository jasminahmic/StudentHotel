namespace StudentHotel.Shared.Constants;

/// <summary>
/// Names of authorization policies (registered in API DependencyInjection).
/// A user without the required role gets 403 Forbidden.
/// </summary>
public static class AuthPolicies
{
    public const string Admin = "Admin";
    public const string AdminOrReceptionist = "AdminOrReceptionist";
    public const string Student = "Student";
}
