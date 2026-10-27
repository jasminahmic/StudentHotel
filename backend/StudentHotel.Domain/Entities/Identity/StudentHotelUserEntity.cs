// StudentHotelUserEntity.cs
using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Catalog;

namespace StudentHotel.Domain.Entities.Identity;

public sealed class StudentHotelUserEntity : BaseEntity
{
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    /// <summary>Empty until the user activates the account and sets a password.</summary>
    public string PasswordHash { get; set; } = string.Empty;
    // Roles (a user normally has exactly one)
    public bool IsAdmin { get; set; }
    public bool IsReceptionist { get; set; }
    public bool IsStudent { get; set; }
    public bool IsKitchenStaff { get; set; }
    public int TokenVersion { get; set; } = 0;// For global revocation
    /// <summary>false = the admin blocked the account; the user cannot log in.</summary>
    public bool IsEnabled { get; set; }

    // Account activation (story #6): the admin creates the user, the user gets an e-mail
    // with a link and sets their own password. Only the HASH of the token is stored.
    /// <summary>When the user set their password. null = not activated yet.</summary>
    public DateTime? ActivatedAtUtc { get; set; }
    public string? ActivationTokenHash { get; set; }
    public DateTime? ActivationTokenExpiresAtUtc { get; set; }

    public ICollection<RefreshTokenEntity> RefreshTokens { get; private set; } = new List<RefreshTokenEntity>();

    // Many-to-many: User's favorite products
    public ICollection<UserProductFavoriteEntity> FavoriteProducts { get; private set; } = new List<UserProductFavoriteEntity>();

    /// <summary>
    /// The role as one value, or null if no flag is set (template demo users).
    /// </summary>
    public UserRole? GetRole() =>
        IsAdmin ? UserRole.Admin :
        IsReceptionist ? UserRole.Receptionist :
        IsStudent ? UserRole.Student :
        IsKitchenStaff ? UserRole.KitchenStaff :
        null;

    /// <summary>
    /// Sets exactly one role flag, so a user never has two roles.
    /// </summary>
    public void SetRole(UserRole role)
    {
        IsAdmin = role == UserRole.Admin;
        IsReceptionist = role == UserRole.Receptionist;
        IsStudent = role == UserRole.Student;
        IsKitchenStaff = role == UserRole.KitchenStaff;
    }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 50;
        public const int EmailMaxLength = 200;

        public const int PasswordMinLength = 8;
        public const int PasswordMaxLength = 100;
        /// <summary>At least one letter and one digit.</summary>
        public const string PasswordPattern = @"^(?=.*[A-Za-z])(?=.*\d).+$";

        public const int ActivationTokenValidHours = 48;
    }
}
