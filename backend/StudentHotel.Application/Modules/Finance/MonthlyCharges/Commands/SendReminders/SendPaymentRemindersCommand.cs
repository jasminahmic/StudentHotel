namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;

/// <summary>
/// Sends a "please pay" e-mail to every student with an overdue unpaid charge (due date has
/// passed) that has had no reminder in the last ReminderIntervalDays days. One e-mail per
/// student lists all of their overdue charges. Run by the daily PaymentRemindersJob (story #15).
/// </summary>
public sealed class SendPaymentRemindersCommand : IRequest<SendPaymentRemindersResultDto>
{
}
