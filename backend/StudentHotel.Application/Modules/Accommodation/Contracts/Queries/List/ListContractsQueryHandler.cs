using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.List;

public sealed class ListContractsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListContractsQuery, PageResult<ListContractsQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<ContractEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["student"] = x => x.Student.Firstname + " " + x.Student.Lastname,
            ["roomNumber"] = x => x.Room.RoomNumber,
            ["startDate"] = x => x.StartDate,
            ["plannedEndDate"] = x => x.PlannedEndDate,
            ["status"] = x => x.Status,
        };

    public async Task<PageResult<ListContractsQueryDto>> Handle(
        ListContractsQuery request, CancellationToken ct)
    {
        var q = ctx.Contracts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Student.Firstname.ToLower().Contains(search)
                          || x.Student.Lastname.ToLower().Contains(search)
                          || x.Student.Email.Contains(search)          // e-mails are stored in lower case
                          || x.Room.RoomNumber.ToLower().Contains(search));
        }

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        if (request.Floor is not null)
            q = q.Where(x => x.Room.Floor == request.Floor);

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "startDate")
            .ThenBy(x => x.Id)
            .Select(x => new ListContractsQueryDto
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.Firstname + " " + x.Student.Lastname,
                StudentEmail = x.Student.Email,
                RoomId = x.RoomId,
                RoomNumber = x.Room.RoomNumber,
                Floor = x.Room.Floor,
                StartDate = x.StartDate,
                PlannedEndDate = x.PlannedEndDate,
                EndDate = x.EndDate,
                Status = x.Status
            });

        return await PageResult<ListContractsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
