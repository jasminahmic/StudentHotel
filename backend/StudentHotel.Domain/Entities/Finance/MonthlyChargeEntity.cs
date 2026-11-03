using StudentHotel.Domain.Common;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Settings;

namespace StudentHotel.Domain.Entities.Finance;

/// <summary>
/// What a student owes for one month of accommodation (story #10).
/// Every active contract (moved in, not moved out yet) gets one charge per month,
/// at the full monthly price from the settings. New charges start as Unpaid.
/// </summary>
public class MonthlyChargeEntity : BaseEntity
{
    /// <summary>
    /// The contract (student + room) this charge belongs to.
    /// </summary>
    public int ContractId { get; set; }
    public ContractEntity Contract { get; set; } = null!;

    /// <summary>
    /// Month the charge is for (Year + Month, e.g. 2026 / 10).
    /// </summary>
    public int Year { get; set; }
    public int Month { get; set; }

    /// <summary>
    /// Amount to pay, copied from the settings when the charge is created,
    /// so a later price change does not change old charges.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Last day to pay without being late.
    /// </summary>
    public DateOnly DueDate { get; set; }

    public ChargeStatus Status { get; set; } = ChargeStatus.Unpaid;

    /// <summary>
    /// When the charge was paid. Null while it is unpaid.
    /// </summary>
    public DateTime? PaidAtUtc { get; set; }

    /// <summary>
    /// When the last "please pay" reminder e-mail for this charge was sent (story #15).
    /// Null = no reminder yet. Used so a student gets at most one reminder per
    /// charge every Constraints.ReminderIntervalDays days.
    /// </summary>
    public DateTime? LastReminderSentAtUtc { get; set; }

    /// <summary>How many reminders were sent for this charge.</summary>
    public int RemindersSent { get; set; }

    /// <summary>
    /// Creates the charge for one contract and month, with the price and due day from the settings.
    /// </summary>
    public static MonthlyChargeEntity Create(int contractId, int year, int month, AppSettingsEntity settings) =>
        new()
        {
            ContractId = contractId,
            Year = year,
            Month = month,
            Amount = settings.MonthlyPrice,
            DueDate = new DateOnly(year, month, settings.DueDay),
            Status = ChargeStatus.Unpaid
        };

    /// <summary>
    /// Marks the charge as paid (Stripe payment or reception's "mark as paid", story #11).
    /// </summary>
    public void MarkAsPaid(DateTime paidAtUtc)
    {
        Status = ChargeStatus.Paid;
        PaidAtUtc = paidAtUtc;
    }

    /// <summary>
    /// A reminder e-mail for this charge was sent (story #15).
    /// </summary>
    public void RecordReminder(DateTime sentAtUtc)
    {
        LastReminderSentAtUtc = sentAtUtc;
        RemindersSent++;
    }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        /// <summary>No charges before the app was used.</summary>
        public const int MinYear = 2020;

        /// <summary>Charges can be generated at most this many months ahead (next month).</summary>
        public const int MaxMonthsAhead = 1;

        /// <summary>A student gets at most one reminder per unpaid charge in this many days.</summary>
        public const int ReminderIntervalDays = 7;
    }
}
