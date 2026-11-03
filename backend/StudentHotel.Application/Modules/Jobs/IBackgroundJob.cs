namespace StudentHotel.Application.Modules.Jobs;

/// <summary>
/// A task that runs in the background on a schedule (story #15). Each job is a small class that
/// only sends a MediatR command, so the real work stays in a normal, testable handler.
/// Registered in Application DependencyInjection; the scheduler and the job status page
/// find all jobs through IEnumerable&lt;IBackgroundJob&gt;.
/// </summary>
public interface IBackgroundJob
{
    /// <summary>Unique name, also used in the URL (POST /Jobs/{key}/run). See JobKeys.</summary>
    string Key { get; }

    JobSchedule Schedule { get; }

    Task<JobResult> RunAsync(CancellationToken ct);
}

/// <summary>
/// What a run did. Each job decides what the numbers mean (shown on the job status page).
/// </summary>
public sealed record JobResult(int Processed, int Skipped = 0, int Failed = 0);

public static class JobKeys
{
    public const string MonthlyCharges = "monthly-charges";
    public const string PaymentReminders = "payment-reminders";
}
