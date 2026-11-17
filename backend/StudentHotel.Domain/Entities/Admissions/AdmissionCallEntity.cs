using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Admissions;

/// <summary>
/// A public call for admission to the student hotel for one academic year.
/// Students apply to an open call.
/// Owner: Member 1 (Admissions). Added in story #23 (database only).
/// </summary>
public class AdmissionCallEntity : BaseEntity
{
    /// <summary>
    /// Academic year, e.g. "2026/27".
    /// </summary>
    public string AcademicYear { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// First day students can apply.
    /// </summary>
    public DateOnly OpenFromDate { get; set; }

    /// <summary>
    /// Last day students can apply.
    /// </summary>
    public DateOnly OpenToDate { get; set; }

    /// <summary>
    /// Number of beds offered in this call.
    /// </summary>
    public int AvailableBeds { get; set; }

    /// <summary>
    /// Students see only published calls.
    /// </summary>
    public bool IsPublished { get; set; }

    public int CreatedByUserId { get; set; }
    public StudentHotelUserEntity CreatedByUser { get; set; } = null!;

    public ICollection<ApplicationEntity> Applications { get; private set; } = new List<ApplicationEntity>();

    public static class Constraints
    {
        public const int AcademicYearMaxLength = 9;
        public const int TitleMaxLength = 200;
    }
}
