// StudentHotelUserEntity.cs
using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Catalog;

namespace StudentHotel.Domain.Entities.Identity;

public sealed class StudentHotelUserEntity : BaseEntity
{
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    // Roles (a user normally has exactly one)
    public bool IsAdmin { get; set; }
    public bool IsReceptionist { get; set; }
    public bool IsStudent { get; set; }
    public bool IsKitchenStaff { get; set; }
    public int TokenVersion { get; set; } = 0;// For global revocation
    public bool IsEnabled { get; set; }
    public ICollection<RefreshTokenEntity> RefreshTokens { get; private set; } = new List<RefreshTokenEntity>();

    // Many-to-many: User's favorite products
    public ICollection<UserProductFavoriteEntity> FavoriteProducts { get; private set; } = new List<UserProductFavoriteEntity>();

}