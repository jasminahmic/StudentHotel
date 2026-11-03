using StudentHotel.Application.Modules.Jobs;

namespace StudentHotel.Tests.JobTests.UnitTests;

public class JobScheduleUnitTests
{
    private static readonly JobSchedule Monthly = JobSchedule.Monthly(1, new TimeOnly(1, 0));
    private static readonly JobSchedule Daily = JobSchedule.Daily(new TimeOnly(9, 0));

    [Fact]
    public void Monthly_BeforeTheFirst_LastOccurrenceIsPreviousMonth()
    {
        // 1 Dec 00:30 is before 01:00, so the latest planned time is 1 Nov 01:00
        var last = Monthly.LastOccurrence(new DateTime(2026, 12, 1, 0, 30, 0));

        Assert.Equal(new DateTime(2026, 11, 1, 1, 0, 0), last);
    }

    [Fact]
    public void Monthly_AfterTheFirst_NextOccurrenceIsNextMonth()
    {
        var now = new DateTime(2026, 11, 15, 12, 0, 0);

        Assert.Equal(new DateTime(2026, 11, 1, 1, 0, 0), Monthly.LastOccurrence(now));
        Assert.Equal(new DateTime(2026, 12, 1, 1, 0, 0), Monthly.NextOccurrence(now));
    }

    [Fact]
    public void Monthly_InJanuary_LastOccurrenceGoesBackAYear()
    {
        var last = JobSchedule.Monthly(5, new TimeOnly(1, 0)).LastOccurrence(new DateTime(2027, 1, 2, 8, 0, 0));

        Assert.Equal(new DateTime(2026, 12, 5, 1, 0, 0), last);
    }

    [Fact]
    public void Daily_BeforeAndAfterTheTime()
    {
        Assert.Equal(new DateTime(2026, 11, 2, 9, 0, 0), Daily.LastOccurrence(new DateTime(2026, 11, 3, 8, 59, 0)));
        Assert.Equal(new DateTime(2026, 11, 3, 9, 0, 0), Daily.LastOccurrence(new DateTime(2026, 11, 3, 9, 0, 0)));
        Assert.Equal(new DateTime(2026, 11, 4, 9, 0, 0), Daily.NextOccurrence(new DateTime(2026, 11, 3, 10, 0, 0)));
    }

    [Fact]
    public void IsDue_NeverRan_IsDue()
    {
        Assert.True(Daily.IsDue(new DateTime(2026, 11, 3, 10, 0, 0), lastStartedLocal: null));
    }

    [Fact]
    public void IsDue_RanAfterLatestPlannedTime_IsNotDue()
    {
        Assert.False(Daily.IsDue(new DateTime(2026, 11, 3, 15, 0, 0), new DateTime(2026, 11, 3, 9, 0, 30)));
    }

    [Fact]
    public void IsDue_ApiWasOffOnTheFirst_IsDueWhenBack()
    {
        // Last run was in November; the API was off on 1 Dec 01:00 and starts again on 2 Dec
        Assert.True(Monthly.IsDue(new DateTime(2026, 12, 2, 8, 0, 0), new DateTime(2026, 11, 1, 1, 0, 5)));
    }

    [Fact]
    public void Monthly_DayAfter28_IsNotAllowed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => JobSchedule.Monthly(31, new TimeOnly(1, 0)));
    }
}
