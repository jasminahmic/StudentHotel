using System.Linq.Expressions;
using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Application.Modules.Jobs.Queries.ListRuns;

public sealed class ListJobRunsQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<ListJobRunsQuery, PageResult<ListJobRunsQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<JobRunEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["startedAt"] = x => x.StartedAtUtc,
            ["job"] = x => x.JobKey,
            ["trigger"] = x => x.Trigger,
            ["status"] = x => x.Status,
            ["processed"] = x => x.ItemsProcessed,
        };

    public async Task<PageResult<ListJobRunsQueryDto>> Handle(ListJobRunsQuery request, CancellationToken ct)
    {
        var q = ctx.JobRuns.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.JobKey))
            q = q.Where(x => x.JobKey == request.JobKey);

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        if (request.Trigger is not null)
            q = q.Where(x => x.Trigger == request.Trigger);

        if (request.DateFrom is not null)
        {
            var fromUtc = StartOfDayUtc(request.DateFrom.Value);
            q = q.Where(x => x.StartedAtUtc >= fromUtc);
        }

        if (request.DateTo is not null)
        {
            var toUtc = StartOfDayUtc(request.DateTo.Value.AddDays(1));
            q = q.Where(x => x.StartedAtUtc < toUtc);
        }

        // No sort chosen -> newest first. Id is unique, so ThenBy gives a stable order between pages.
        var sorted = string.IsNullOrWhiteSpace(request.SortBy)
            ? q.OrderByDescending(x => x.StartedAtUtc).ThenByDescending(x => x.Id)
            : q.SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "startedAt")
               .ThenByDescending(x => x.Id);

        var projectedQuery = sorted.Select(x => new ListJobRunsQueryDto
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
        });

        return await PageResult<ListJobRunsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private DateTime StartOfDayUtc(DateOnly day) =>
        TimeZoneInfo.ConvertTimeToUtc(day.ToDateTime(TimeOnly.MinValue), clock.LocalTimeZone);
}
