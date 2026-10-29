using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.List;

public sealed class ListMonthlyChargesQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<ListMonthlyChargesQuery, PageResult<ListMonthlyChargesQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<MonthlyChargeEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["student"] = x => x.Contract.Student.Firstname + " " + x.Contract.Student.Lastname,
            ["roomNumber"] = x => x.Contract.Room.RoomNumber,
            ["period"] = x => x.Year * 100 + x.Month,        // 202610 = October 2026
            ["amount"] = x => x.Amount,
            ["dueDate"] = x => x.DueDate,
            ["status"] = x => x.Status,
        };

    public async Task<PageResult<ListMonthlyChargesQueryDto>> Handle(
        ListMonthlyChargesQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        var q = ctx.MonthlyCharges.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Contract.Student.Firstname.ToLower().Contains(search)
                          || x.Contract.Student.Lastname.ToLower().Contains(search)
                          || x.Contract.Student.Email.Contains(search)          // e-mails are stored in lower case
                          || x.Contract.Room.RoomNumber.ToLower().Contains(search));
        }

        if (request.Year is not null)
            q = q.Where(x => x.Year == request.Year);

        if (request.Month is not null)
            q = q.Where(x => x.Month == request.Month);

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        if (request.Overdue == true)
            q = q.Where(x => x.Status == ChargeStatus.Unpaid && x.DueDate < today);

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "period")
            .ThenBy(x => x.Id)
            .Select(x => new ListMonthlyChargesQueryDto
            {
                Id = x.Id,
                ContractId = x.ContractId,
                StudentName = x.Contract.Student.Firstname + " " + x.Contract.Student.Lastname,
                StudentEmail = x.Contract.Student.Email,
                RoomNumber = x.Contract.Room.RoomNumber,
                Year = x.Year,
                Month = x.Month,
                Amount = x.Amount,
                DueDate = x.DueDate,
                Status = x.Status,
                PaidAtUtc = x.PaidAtUtc,
                IsOverdue = x.Status == ChargeStatus.Unpaid && x.DueDate < today
            });

        return await PageResult<ListMonthlyChargesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
