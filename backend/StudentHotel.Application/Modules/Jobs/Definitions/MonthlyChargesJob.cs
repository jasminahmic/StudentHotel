using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

namespace StudentHotel.Application.Modules.Jobs.Definitions;

/// <summary>
/// On the 1st of every month at 01:00: creates the charges for the new month.
/// Same command as reception's "Generate" button (story #10), so existing charges are
/// skipped and running it again is safe.
/// Result: Processed = charges created, Skipped = contracts that already had a charge.
/// </summary>
public sealed class MonthlyChargesJob(ISender sender, TimeProvider clock) : IBackgroundJob
{
    public string Key => JobKeys.MonthlyCharges;

    public JobSchedule Schedule { get; } = JobSchedule.Monthly(1, new TimeOnly(1, 0));

    public async Task<JobResult> RunAsync(CancellationToken ct)
    {
        var today = clock.GetLocalNow();

        var result = await sender.Send(new GenerateMonthlyChargesCommand
        {
            Year = today.Year,
            Month = today.Month
        }, ct);

        return new JobResult(result.Created, result.Skipped);
    }
}
