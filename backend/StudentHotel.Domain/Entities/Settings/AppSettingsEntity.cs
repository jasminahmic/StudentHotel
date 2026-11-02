using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Settings;

/// <summary>
/// Hotel settings: a table with a single row (seeded).
/// The admin edits it on the settings page (story #14). A change only affects
/// charges created after it: old charges keep their own amount and due date.
/// </summary>
public class AppSettingsEntity : BaseEntity
{
    /// <summary>
    /// Price of one bed for one month, used for new monthly charges.
    /// </summary>
    public decimal MonthlyPrice { get; set; }

    /// <summary>
    /// Day of the month by which the monthly charge must be paid.
    /// </summary>
    public int DueDay { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        /// <summary>A bed is never free: the price must be above 0.</summary>
        public const decimal MonthlyPriceMin = 0.01m;

        /// <summary>Upper limit against typing errors (e.g. 15000 instead of 150).</summary>
        public const decimal MonthlyPriceMax = 5000m;

        public const int DueDayMin = 1;

        /// <summary>28, so the due day exists in every month (February too).</summary>
        public const int DueDayMax = 28;
    }
}
