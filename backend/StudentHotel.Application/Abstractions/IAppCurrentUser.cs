namespace StudentHotel.Application.Abstractions;

/// <summary>
/// Represents the currently logged-in user in the system.
/// </summary>
public interface IAppCurrentUser
{
    /// <summary>
    /// User identifier (UserId).
    /// </summary>
    int? UserId { get; }

    /// <summary>
    /// User Email. (optional)
    /// </summary>
    string? Email { get; }

    /// <summary>
    /// Indicates whether the user is logged in.
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Indicates whether the user is an administrator.
    /// </summary>
    bool IsAdmin { get; }

    /// <summary>
    /// Indicates whether the user works at the reception desk.
    /// </summary>
    bool IsReceptionist { get; }

    /// <summary>
    /// Indicates whether the user is a student living in the hotel.
    /// </summary>
    bool IsStudent { get; }

    /// <summary>
    /// Indicates whether the user works in the kitchen.
    /// </summary>
    bool IsKitchenStaff { get; }
}