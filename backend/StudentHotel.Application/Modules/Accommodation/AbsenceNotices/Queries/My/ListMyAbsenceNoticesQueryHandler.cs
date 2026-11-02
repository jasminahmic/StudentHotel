using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.My;

public sealed class ListMyAbsenceNoticesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<ListMyAbsenceNoticesQuery, PageResult<ListMyAbsenceNoticesQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<AbsenceNoticeEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["leaveDate"] = x => x.LeaveDate,
            ["returnDate"] = x => x.ReturnDate,
        };

    public async Task<PageResult<ListMyAbsenceNoticesQueryDto>> Handle(
        ListMyAbsenceNoticesQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        // Only the student's own notices, from all of their contracts (old ones too)
        var q = ctx.AbsenceNotices
            .AsNoTracking()
            .Where(x => x.Contract.StudentId == currentUser.UserId);

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "leaveDate")
            .ThenBy(x => x.Id)
            .Select(x => new ListMyAbsenceNoticesQueryDto
            {
                Id = x.Id,
                RoomNumber = x.Contract.Room.RoomNumber,
                LeaveDate = x.LeaveDate,
                ReturnDate = x.ReturnDate,
                Note = x.Note,
                Status = x.Contract.Status != ContractStatus.Active || x.ReturnDate <= today
                    ? AbsenceStatus.Finished
                    : x.LeaveDate > today ? AbsenceStatus.Upcoming : AbsenceStatus.Away
            });

        return await PageResult<ListMyAbsenceNoticesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
