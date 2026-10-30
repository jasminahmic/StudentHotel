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
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        /// <summary>No charges before the app was used.</summary>
        public const int MinYear = 2020;

        /// <summary>Charges can be generated at most this many months ahead (next month).</summary>
        public const int MaxMonthsAhead = 1;
    }
}
