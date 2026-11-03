using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;

namespace StudentHotel.Application.Modules.Jobs.Definitions;

/// <summary>
/// Every day at 09:00: e-mails students who have an overdue unpaid charge
/// (at most one reminder per charge every 7 days, see SendPaymentRemindersCommand).
/// Result: Processed = e-mails sent, Failed = e-mails that could not be sent.
/// </summary>
public sealed class PaymentRemindersJob(ISender sender) : IBackgroundJob
{
    public string Key => JobKeys.PaymentReminders;

    public JobSchedule Schedule { get; } = JobSchedule.Daily(new TimeOnly(9, 0));

    public async Task<JobResult> RunAsync(CancellationToken ct)
    {
        var result = await sender.Send(new SendPaymentRemindersCommand(), ct);

        return new JobResult(result.EmailsSent, Failed: result.EmailsFailed);
    }
}
