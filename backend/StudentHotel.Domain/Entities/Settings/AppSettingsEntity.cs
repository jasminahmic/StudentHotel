using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Settings;

/// <summary>
/// Hotel settings: a table with a single row (seeded).
/// The admin will edit it on the settings page (story #14).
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
        public const int DueDayMin = 1;

        /// <summary>28, so the due day exists in every month (February too).</summary>
        public const int DueDayMax = 28;
    }
}
