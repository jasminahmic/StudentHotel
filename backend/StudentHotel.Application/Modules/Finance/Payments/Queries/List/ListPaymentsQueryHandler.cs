using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Finance.Payments.Queries.List;

public sealed class ListPaymentsQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<ListPaymentsQuery, PageResult<ListPaymentsQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<PaymentEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["paidAt"] = x => x.PaidAtUtc,
            ["student"] = x => x.MonthlyCharge.Contract.Student.Firstname + " " + x.MonthlyCharge.Contract.Student.Lastname,
            ["roomNumber"] = x => x.MonthlyCharge.Contract.Room.RoomNumber,
            ["period"] = x => x.MonthlyCharge.Year * 100 + x.MonthlyCharge.Month,   // 202610 = October 2026
            ["amount"] = x => x.Amount,
            ["method"] = x => x.Method,
        };

    public async Task<PageResult<ListPaymentsQueryDto>> Handle(ListPaymentsQuery request, CancellationToken ct)
    {
        var q = ctx.Payments.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.MonthlyCharge.Contract.Student.Firstname.ToLower().Contains(search)
                          || x.MonthlyCharge.Contract.Student.Lastname.ToLower().Contains(search)
                          || x.MonthlyCharge.Contract.Student.Email.Contains(search)     // e-mails are stored in lower case
                          || x.MonthlyCharge.Contract.Room.RoomNumber.ToLower().Contains(search));
        }

        if (request.Method is not null)
            q = q.Where(x => x.Method == request.Method);

        // The dates are local days (what the user picks), the payment time is stored in UTC
        if (request.DateFrom is not null)
        {
            var fromUtc = StartOfDayUtc(request.DateFrom.Value);
            q = q.Where(x => x.PaidAtUtc >= fromUtc);
        }

        if (request.DateTo is not null)
        {
            var toUtc = StartOfDayUtc(request.DateTo.Value.AddDays(1));
            q = q.Where(x => x.PaidAtUtc < toUtc);
        }

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "paidAt")
            .ThenBy(x => x.Id)
            .Select(x => new ListPaymentsQueryDto
            {
                Id = x.Id,
                MonthlyChargeId = x.MonthlyChargeId,
                StudentName = x.MonthlyCharge.Contract.Student.Firstname + " " + x.MonthlyCharge.Contract.Student.Lastname,
                StudentEmail = x.MonthlyCharge.Contract.Student.Email,
                RoomNumber = x.MonthlyCharge.Contract.Room.RoomNumber,
                Year = x.MonthlyCharge.Year,
                Month = x.MonthlyCharge.Month,
                Amount = x.Amount,
                Method = x.Method,
                PaidAtUtc = x.PaidAtUtc,
                StripePaymentIntentId = x.StripePaymentIntentId,
                // Users without a name (e.g. an old seeded admin) are shown by their e-mail
                RecordedByName = x.RecordedByUser == null ? null
                    : x.RecordedByUser.Firstname == "" && x.RecordedByUser.Lastname == "" ? x.RecordedByUser.Email
                    : x.RecordedByUser.Firstname + " " + x.RecordedByUser.Lastname,
                Note = x.Note
            });

        return await PageResult<ListPaymentsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private DateTime StartOfDayUtc(DateOnly day) =>
        TimeZoneInfo.ConvertTimeToUtc(day.ToDateTime(TimeOnly.MinValue), clock.LocalTimeZone);
}
