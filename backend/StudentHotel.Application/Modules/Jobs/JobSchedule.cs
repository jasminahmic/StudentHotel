namespace StudentHotel.Application.Modules.Jobs;

public enum JobScheduleKind
{
    /// <summary>Every day at Time.</summary>
    Daily = 1,

    /// <summary>Every month on DayOfMonth at Time.</summary>
    Monthly = 2
}

/// <summary>
/// When a background job should run, in the hotel's local time (e.g. "every month on the 1st at 01:00").
/// Only plain calculations, so it is easy to unit test.
///
/// How the scheduler uses it: every minute it asks "when was the latest planned time?"
/// (LastOccurrence). If the job has not started since then, it is due. Because of this, a run
/// that was missed while the API was off happens as soon as the API is running again.
/// </summary>
public sealed record JobSchedule(JobScheduleKind Kind, int DayOfMonth, TimeOnly Time)
{
    public static JobSchedule Daily(TimeOnly time) => new(JobScheduleKind.Daily, 0, time);

    /// <summary>Day 1–28, so the day exists in every month.</summary>
    public static JobSchedule Monthly(int dayOfMonth, TimeOnly time)
    {
        if (dayOfMonth is < 1 or > 28)
            throw new ArgumentOutOfRangeException(nameof(dayOfMonth), "Day must be between 1 and 28.");

        return new(JobScheduleKind.Monthly, dayOfMonth, time);
    }

    /// <summary>The latest planned time that is not in the future.</summary>
    public DateTime LastOccurrence(DateTime localNow)
    {
        if (Kind == JobScheduleKind.Daily)
        {
            var today = localNow.Date + Time.ToTimeSpan();
            return today <= localNow ? today : today.AddDays(-1);
        }

        var thisMonth = new DateTime(localNow.Year, localNow.Month, DayOfMonth) + Time.ToTimeSpan();
        return thisMonth <= localNow ? thisMonth : thisMonth.AddMonths(-1);
    }

    /// <summary>The first planned time after now.</summary>
    public DateTime NextOccurrence(DateTime localNow) =>
        Kind == JobScheduleKind.Daily
            ? LastOccurrence(localNow).AddDays(1)
            : LastOccurrence(localNow).AddMonths(1);

    /// <summary>
    /// true = the job has not started since its latest planned time (never ran, or the run was missed).
    /// A manual run after the planned time also counts, so "Run now" does not cause a second run.
    /// </summary>
    public bool IsDue(DateTime localNow, DateTime? lastStartedLocal) =>
        lastStartedLocal is null || lastStartedLocal < LastOccurrence(localNow);
}
