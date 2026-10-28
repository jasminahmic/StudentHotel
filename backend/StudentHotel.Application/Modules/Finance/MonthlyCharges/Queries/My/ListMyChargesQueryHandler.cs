using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.My;

public sealed class ListMyChargesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<ListMyChargesQuery, PageResult<ListMyChargesQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<MonthlyChargeEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["period"] = x => x.Year * 100 + x.Month,        // 202610 = October 2026
            ["amount"] = x => x.Amount,
            ["dueDate"] = x => x.DueDate,
            ["status"] = x => x.Status,
        };

    public async Task<PageResult<ListMyChargesQueryDto>> Handle(
        ListMyChargesQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        // Only the student's own charges, from all of their contracts (old ones too)
        var q = ctx.MonthlyCharges
            .AsNoTracking()
            .Where(x => x.Contract.StudentId == currentUser.UserId);

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "period")
            .ThenBy(x => x.Id)
            .Select(x => new ListMyChargesQueryDto
            {
                Id = x.Id,
                RoomNumber = x.Contract.Room.RoomNumber,
                Year = x.Year,
                Month = x.Month,
                Amount = x.Amount,
                DueDate = x.DueDate,
                Status = x.Status,
                PaidAtUtc = x.PaidAtUtc,
                IsOverdue = x.Status == ChargeStatus.Unpaid && x.DueDate < today
            });

        return await PageResult<ListMyChargesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
