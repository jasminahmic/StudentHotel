namespace StudentHotel.Application.Modules.Identity.Users;

/// <summary>
/// Account status shown to the admin. Not a column: it is worked out from
/// IsEnabled and ActivatedAtUtc (disabled wins over pending).
/// </summary>
public enum UserStatus
{
    Active = 1,
    PendingActivation = 2,
    Disabled = 3
}
