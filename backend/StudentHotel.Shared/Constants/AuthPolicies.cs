namespace StudentHotel.Shared.Constants;

/// <summary>
/// Names of authorization policies (registered in API DependencyInjection).
/// A user without the required role gets 403 Forbidden.
/// </summary>
public static class AuthPolicies
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string AdminOrReceptionist = "AdminOrReceptionist";
    public const string Student = "Student";

    /// <summary>Hotel staff: admin, reception or kitchen (e.g. the kitchen's "is paid?" check).</summary>
    public const string Staff = "Staff";
}
