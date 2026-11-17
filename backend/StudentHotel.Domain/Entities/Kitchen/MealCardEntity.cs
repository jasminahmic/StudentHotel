using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Kitchen;

/// <summary>
/// A student's meal card, scanned in the kitchen. The kitchen checks
/// "is paid?" (GET /Payments/is-paid) before it serves a meal.
/// Owner: Member 3 (Kitchen). Added in story #23 (database only).
/// </summary>
public class MealCardEntity : BaseEntity
{
    public int StudentId { get; set; }
    public StudentHotelUserEntity Student { get; set; } = null!;

    /// <summary>
    /// Number printed on the card (unique).
    /// </summary>
    public string CardNumber { get; set; } = string.Empty;

    public DateTime IssuedAtUtc { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Why the card was blocked, e.g. "Lost". (optional)
    /// </summary>
    public string? BlockedReason { get; set; }

    public static class Constraints
    {
        public const int CardNumberMaxLength = 20;
        public const int BlockedReasonMaxLength = 300;
    }
}
