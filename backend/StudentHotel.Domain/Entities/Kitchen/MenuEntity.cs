using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Kitchen;

/// <summary>
/// What is served on a given day: one meal per date and meal type.
/// Owner: Member 3 (Kitchen). Added in story #23 (database only).
/// </summary>
public class MenuEntity : BaseEntity
{
    public DateOnly Date { get; set; }

    public MealType MealType { get; set; }

    public int MealId { get; set; }
    public MealEntity Meal { get; set; } = null!;

    public string? Note { get; set; }

    public static class Constraints
    {
        public const int NoteMaxLength = 300;
    }
}
