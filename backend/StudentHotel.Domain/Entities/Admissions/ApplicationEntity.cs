using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Admissions;

/// <summary>
/// A student's application to an admission call. The criteria (grade average,
/// income, distance) give the points, and the points give the rank.
/// Owner: Member 1 (Admissions). Added in story #23 (database only).
/// </summary>
public class ApplicationEntity : BaseEntity
{
    public int AdmissionCallId { get; set; }
    public AdmissionCallEntity AdmissionCall { get; set; } = null!;

    public int StudentId { get; set; }
    public StudentHotelUserEntity Student { get; set; } = null!;

    public int FacultyId { get; set; }
    public FacultyEntity Faculty { get; set; } = null!;

    /// <summary>
    /// Year of study (1-6).
    /// </summary>
    public int StudyYear { get; set; }

    /// <summary>
    /// Grade average so far (6.00-10.00).
    /// </summary>
    public decimal GradeAverage { get; set; }

    /// <summary>
    /// Monthly household income per family member, in KM.
    /// </summary>
    public decimal IncomePerMember { get; set; }

    public string HomeCity { get; set; } = string.Empty;

    /// <summary>
    /// Distance from the home city to the student hotel, in km.
    /// </summary>
    public int DistanceKm { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    /// <summary>
    /// Points calculated from the criteria.
    /// </summary>
    public decimal Points { get; set; }

    /// <summary>
    /// Place on the ranking list. Null until the ranking is made.
    /// </summary>
    public int? RankPosition { get; set; }

    public DateTime SubmittedAtUtc { get; set; }

    public int? ReviewedByUserId { get; set; }
    public StudentHotelUserEntity? ReviewedByUser { get; set; }

    public string? ReviewNote { get; set; }

    public ICollection<ApplicationDocumentEntity> Documents { get; private set; } = new List<ApplicationDocumentEntity>();

    public static class Constraints
    {
        public const int StudyYearMin = 1;
        public const int StudyYearMax = 6;
        public const int HomeCityMaxLength = 100;
        public const int ReviewNoteMaxLength = 500;
    }
}
