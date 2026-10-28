using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// Accommodation contract: a student lives in a room (move-in #8, move-out #9).
/// Every active contract takes one bed, so a room is full when its
/// active contracts reach its capacity. An ended contract stays in the
/// database as the room's history.
/// </summary>
public class ContractEntity : BaseEntity
{
    /// <summary>
    /// The student who lives in the room.
    /// </summary>
    public int StudentId { get; set; }
    public StudentHotelUserEntity Student { get; set; } = null!;

    /// <summary>
    /// The room the student lives in.
    /// </summary>
    public int RoomId { get; set; }
    public RoomEntity Room { get; set; } = null!;

    /// <summary>
    /// Move-in date.
    /// </summary>
    public DateOnly StartDate { get; set; }

    /// <summary>
    /// Date the contract is planned to end (e.g. end of the academic year).
    /// </summary>
    public DateOnly PlannedEndDate { get; set; }

    public ContractStatus Status { get; set; } = ContractStatus.Active;

    /// <summary>
    /// Internal note written at move-in. (optional)
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Actual move-out date. Set when the contract ends, null while it is active.
    /// </summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// Internal note written at move-out, e.g. the reason or the state of the room. (optional)
    /// </summary>
    public string? EndNote { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        /// <summary>A late move-in can be entered up to this many days after it happened.</summary>
        public const int StartDateMaxDaysInPast = 30;

        /// <summary>A bed can be booked at most this many days ahead.</summary>
        public const int StartDateMaxDaysInFuture = 180;

        /// <summary>One contract covers at most one academic year.</summary>
        public const int MaxDurationMonths = 12;

        public const int NoteMaxLength = 500;

        /// <summary>A move-out can be entered up to this many days after it happened.</summary>
        public const int EndDateMaxDaysInPast = 30;
    }
}
