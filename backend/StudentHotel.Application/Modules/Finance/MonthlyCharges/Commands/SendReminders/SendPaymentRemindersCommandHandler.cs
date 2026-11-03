using Microsoft.Extensions.Logging;

namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;

public sealed class SendPaymentRemindersCommandHandler(
    IAppDbContext ctx,
    PaymentReminderMailer mailer,
    TimeProvider clock,
    ILogger<SendPaymentRemindersCommandHandler> logger)
    : IRequestHandler<SendPaymentRemindersCommand, SendPaymentRemindersResultDto>
{
    public async Task<SendPaymentRemindersResultDto> Handle(SendPaymentRemindersCommand request, CancellationToken ct)
    {
        var nowUtc = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var lastReminderCutoff = nowUtc.AddDays(-MonthlyChargeEntity.Constraints.ReminderIntervalDays);

        // 1) Students who have at least one overdue charge that needs a reminder now
        var studentIds = await ctx.MonthlyCharges
            .Where(x => x.Status == ChargeStatus.Unpaid
                     && x.DueDate < today
                     && (x.LastReminderSentAtUtc == null || x.LastReminderSentAtUtc <= lastReminderCutoff))
            .Select(x => x.Contract.StudentId)
            .Distinct()
            .ToListAsync(ct);

        // 2) All overdue charges of those students, so one e-mail shows everything they owe
        var overdueCharges = await ctx.MonthlyCharges
            .Include(x => x.Contract).ThenInclude(x => x.Student)
            .Where(x => x.Status == ChargeStatus.Unpaid
                     && x.DueDate < today
                     && studentIds.Contains(x.Contract.StudentId))
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync(ct);

        int sent = 0, failed = 0, chargesReminded = 0;

        foreach (var studentCharges in overdueCharges.GroupBy(x => x.Contract.StudentId))
        {
            var charges = studentCharges.ToList();
            var student = charges[0].Contract.Student;

            try
            {
                await mailer.SendAsync(student, charges, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // One bad address must not stop the others; this student is tried again next run
                logger.LogWarning(ex, "Payment reminder to {Email} could not be sent.", student.Email);
                failed++;
                continue;
            }

            foreach (var charge in charges)
                charge.RecordReminder(nowUtc);

            // Saved per student: if the job stops halfway, nobody gets the same e-mail twice
            await ctx.SaveChangesAsync(ct);

            sent++;
            chargesReminded += charges.Count;
        }

        return new SendPaymentRemindersResultDto
        {
            EmailsSent = sent,
            EmailsFailed = failed,
            ChargesReminded = chargesReminded
        };
    }
}
