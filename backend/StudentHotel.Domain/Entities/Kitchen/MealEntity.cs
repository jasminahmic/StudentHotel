using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Kitchen;

/// <summary>
/// A dish the kitchen can cook. The daily menu points to a meal.
/// Owner: Member 3 (Kitchen). Added in story #23 (database only).
/// </summary>
public class MealEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public MealType MealType { get; set; }

    public string? Description { get; set; }

    public bool IsVegetarian { get; set; }

    /// <summary>
    /// Allergens as free text, e.g. "gluten, milk".
    /// </summary>
    public string? Allergens { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int DescriptionMaxLength = 500;
        public const int AllergensMaxLength = 200;
    }
}
