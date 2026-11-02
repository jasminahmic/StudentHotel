using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.List;

public sealed class ListAbsenceNoticesQueryHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<ListAbsenceNoticesQuery, PageResult<ListAbsenceNoticesQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<AbsenceNoticeEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["student"] = x => x.Contract.Student.Firstname + " " + x.Contract.Student.Lastname,
            ["roomNumber"] = x => x.Contract.Room.RoomNumber,
            ["leaveDate"] = x => x.LeaveDate,
            ["returnDate"] = x => x.ReturnDate,
        };

    public async Task<PageResult<ListAbsenceNoticesQueryDto>> Handle(
        ListAbsenceNoticesQuery request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        var q = ctx.AbsenceNotices.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Contract.Student.Firstname.ToLower().Contains(search)
                          || x.Contract.Student.Lastname.ToLower().Contains(search)
                          || x.Contract.Student.Email.Contains(search)          // e-mails are stored in lower case
                          || x.Contract.Room.RoomNumber.ToLower().Contains(search));
        }

        if (request.Floor is not null)
            q = q.Where(x => x.Contract.Room.Floor == request.Floor);

        // A student who moved out is no longer expected back, whatever the notice says
        q = request.Status switch
        {
            AbsenceStatus.Upcoming => q.Where(x => x.Contract.Status == ContractStatus.Active && x.LeaveDate > today),
            AbsenceStatus.Away => q.Where(x => x.Contract.Status == ContractStatus.Active && x.LeaveDate <= today && x.ReturnDate > today),
            AbsenceStatus.Finished => q.Where(x => x.Contract.Status != ContractStatus.Active || x.ReturnDate <= today),
            _ => q
        };

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "returnDate")
            .ThenBy(x => x.Id)
            .Select(x => new ListAbsenceNoticesQueryDto
            {
                Id = x.Id,
                StudentName = x.Contract.Student.Firstname + " " + x.Contract.Student.Lastname,
                StudentEmail = x.Contract.Student.Email,
                RoomNumber = x.Contract.Room.RoomNumber,
                Floor = x.Contract.Room.Floor,
                LeaveDate = x.LeaveDate,
                ReturnDate = x.ReturnDate,
                Note = x.Note,
                Status = x.Contract.Status != ContractStatus.Active || x.ReturnDate <= today
                    ? AbsenceStatus.Finished
                    : x.LeaveDate > today ? AbsenceStatus.Upcoming : AbsenceStatus.Away
            });

        return await PageResult<ListAbsenceNoticesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
