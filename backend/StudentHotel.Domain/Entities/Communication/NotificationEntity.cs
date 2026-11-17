using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Communication;

/// <summary>
/// A message shown to one user in the app.
/// Owner: Member 3 (Communication). Added in story #23 (database only).
/// </summary>
public class NotificationEntity : BaseEntity
{
    /// <summary>
    /// The user who receives the notification.
    /// </summary>
    public int UserId { get; set; }
    public StudentHotelUserEntity User { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; } = NotificationType.Info;

    public bool IsRead { get; set; }

    public DateTime? ReadAtUtc { get; set; }

    /// <summary>
    /// Staff member who sent it. Null when the system sent it.
    /// </summary>
    public int? CreatedByUserId { get; set; }
    public StudentHotelUserEntity? CreatedByUser { get; set; }

    public static class Constraints
    {
        public const int TitleMaxLength = 150;
        public const int MessageMaxLength = 1000;
    }
}
