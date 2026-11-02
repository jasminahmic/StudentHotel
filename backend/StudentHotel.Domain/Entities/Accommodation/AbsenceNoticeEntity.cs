using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// A student's notice that they will be away from the hotel (story #12).
/// The student is away from LeaveDate up to, but not including, ReturnDate.
/// The bed stays taken and monthly charges do not change during an absence.
/// </summary>
public class AbsenceNoticeEntity : BaseEntity
{
    /// <summary>
    /// The contract (student + room) the notice belongs to.
    /// </summary>
    public int ContractId { get; set; }
    public ContractEntity Contract { get; set; } = null!;

    /// <summary>
    /// First day away.
    /// </summary>
    public DateOnly LeaveDate { get; set; }

    /// <summary>
    /// Day the student is back. Moved to today if the student returns early.
    /// </summary>
    public DateOnly ReturnDate { get; set; }

    /// <summary>
    /// Message for the reception, e.g. where the student is going. (optional)
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        /// <summary>A notice can be sent at most this many days before leaving.</summary>
        public const int LeaveDateMaxDaysInFuture = 180;

        /// <summary>One notice covers at most this many days.</summary>
        public const int MaxDurationDays = 90;

        public const int NoteMaxLength = 300;
    }
}
