using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// A student on the blacklist (story #13). While the entry is active
/// (LiftedAtUtc is null) the student cannot move in. A student who already
/// lives in a room stays there; the block applies to the next move-in.
/// When reception or admin lifts the entry it stays in the database as history.
/// The date it was added is CreatedAtUtc (from BaseEntity).
/// </summary>
public class BlacklistEntryEntity : BaseEntity
{
    /// <summary>
    /// The blacklisted student.
    /// </summary>
    public int StudentId { get; set; }
    public StudentHotelUserEntity Student { get; set; } = null!;

    public BlacklistCategory Category { get; set; }

    /// <summary>
    /// What happened, e.g. "Left owing 3 months of rent."
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// The receptionist or admin who added the entry.
    /// </summary>
    public int? AddedByUserId { get; set; }
    public StudentHotelUserEntity? AddedByUser { get; set; }

    /// <summary>
    /// When the entry was lifted. null = the entry is active and blocks move-in.
    /// </summary>
    public DateTime? LiftedAtUtc { get; set; }

    /// <summary>
    /// The receptionist or admin who lifted the entry.
    /// </summary>
    public int? LiftedByUserId { get; set; }
    public StudentHotelUserEntity? LiftedByUser { get; set; }

    /// <summary>
    /// Why the entry was lifted, e.g. "Debt paid in full." (optional)
    /// </summary>
    public string? LiftNote { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int ReasonMinLength = 5;
        public const int ReasonMaxLength = 500;
        public const int LiftNoteMaxLength = 300;
    }
}
