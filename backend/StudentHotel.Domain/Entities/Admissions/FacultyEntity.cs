using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Admissions;

/// <summary>
/// Lookup table of faculties. An application points to a faculty,
/// so each faculty name is stored only once.
/// Owner: Member 1 (Admissions). Added in story #23 (database only).
/// </summary>
public class FacultyEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Short name, e.g. "FIT".
    /// </summary>
    public string ShortName { get; set; } = string.Empty;

    public string? City { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int ShortNameMaxLength = 20;
        public const int CityMaxLength = 100;
    }
}
