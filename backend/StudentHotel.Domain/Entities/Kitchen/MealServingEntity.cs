using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Domain.Entities.Kitchen;

/// <summary>
/// One meal given to a student: which card, which menu, when and by whom.
/// A card can get each menu only once.
/// Owner: Member 3 (Kitchen). Added in story #23 (database only).
/// </summary>
public class MealServingEntity : BaseEntity
{
    public int MealCardId { get; set; }
    public MealCardEntity MealCard { get; set; } = null!;

    public int MenuId { get; set; }
    public MenuEntity Menu { get; set; } = null!;

    public DateTime ServedAtUtc { get; set; }

    /// <summary>
    /// Kitchen staff member who served the meal.
    /// </summary>
    public int ServedByUserId { get; set; }
    public StudentHotelUserEntity ServedByUser { get; set; } = null!;
}
