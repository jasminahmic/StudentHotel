using StudentHotel.Application.Modules.Jobs.Queries.ListRuns;
using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Application.Modules.Jobs.Queries.Overview;

public sealed class GetJobsOverviewQueryHandler(
    IAppDbContext ctx,
    IEnumerable<IBackgroundJob> jobs,
    IJobRunner jobRunner,
    TimeProvider clock)
    : IRequestHandler<GetJobsOverviewQuery, List<GetJobsOverviewQueryDto>>
{
    public async Task<List<GetJobsOverviewQueryDto>> Handle(GetJobsOverviewQuery request, CancellationToken ct)
    {
        var nowUtc = clock.GetUtcNow().UtcDateTime;
        var localNow = clock.GetLocalNow().DateTime;
        var result = new List<GetJobsOverviewQueryDto>();

        // Only a few jobs, so one small query per job is fine
        foreach (var job in jobs)
        {
            var lastRun = await ctx.JobRuns
                .AsNoTracking()
                .Where(x => x.JobKey == job.Key)
                .OrderByDescending(x => x.StartedAtUtc).ThenByDescending(x => x.Id)
                .Select(x => new ListJobRunsQueryDto
                {
                    Id = x.Id,
                    JobKey = x.JobKey,
                    Trigger = x.Trigger,
                    StartedByName = x.StartedByUser == null ? null : x.StartedByUser.Firstname + " " + x.StartedByUser.Lastname,
                    StartedAtUtc = x.StartedAtUtc,
                    FinishedAtUtc = x.FinishedAtUtc,
                    Status = x.Status,
                    ItemsProcessed = x.ItemsProcessed,
                    ItemsSkipped = x.ItemsSkipped,
                    ItemsFailed = x.ItemsFailed,
                    Error = x.Error
                })
                .FirstOrDefaultAsync(ct);

            var lastSuccessAtUtc = await ctx.JobRuns
                .Where(x => x.JobKey == job.Key && x.Status == JobRunStatus.Succeeded)
                .MaxAsync(x => (DateTime?)x.FinishedAtUtc, ct);

            DateTime? lastStartedLocal = lastRun is null
                ? null
                : TimeZoneInfo.ConvertTimeFromUtc(lastRun.StartedAtUtc, clock.LocalTimeZone);

            var nextRunAtUtc = job.Schedule.IsDue(localNow, lastStartedLocal)
                ? nowUtc
                : TimeZoneInfo.ConvertTimeToUtc(job.Schedule.NextOccurrence(localNow), clock.LocalTimeZone);

            result.Add(new GetJobsOverviewQueryDto
            {
                Key = job.Key,
                ScheduleKind = job.Schedule.Kind,
                ScheduleDayOfMonth = job.Schedule.DayOfMonth,
                ScheduleTime = job.Schedule.Time.ToString("HH:mm"),
                IsRunning = jobRunner.IsRunning(job.Key),
                NextRunAtUtc = nextRunAtUtc,
                LastRun = lastRun,
                LastSuccessAtUtc = lastSuccessAtUtc
            });
        }

        return result;
    }
}
