using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.List;

public sealed class ListBlacklistEntriesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListBlacklistEntriesQuery, PageResult<ListBlacklistEntriesQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend)
    private static readonly Dictionary<string, Expression<Func<BlacklistEntryEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["student"] = x => x.Student.Firstname + " " + x.Student.Lastname,
            ["category"] = x => x.Category,
            ["addedAt"] = x => x.CreatedAtUtc,
            ["status"] = x => x.LiftedAtUtc == null, // active ones last when ascending
        };

    public async Task<PageResult<ListBlacklistEntriesQueryDto>> Handle(
        ListBlacklistEntriesQuery request, CancellationToken ct)
    {
        var q = ctx.BlacklistEntries.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Student.Firstname.ToLower().Contains(search)
                          || x.Student.Lastname.ToLower().Contains(search)
                          || x.Student.Email.Contains(search)); // e-mails are stored in lower case
        }

        if (request.Category is not null)
            q = q.Where(x => x.Category == request.Category);

        if (request.IsActive is not null)
            q = request.IsActive.Value
                ? q.Where(x => x.LiftedAtUtc == null)
                : q.Where(x => x.LiftedAtUtc != null);

        // Days are compared as whole days: "to 5 Nov" includes everything added on 5 Nov
        if (request.AddedFrom is not null)
        {
            var from = request.AddedFrom.Value.ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.CreatedAtUtc >= from);
        }

        if (request.AddedTo is not null)
        {
            var toExclusive = request.AddedTo.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.CreatedAtUtc < toExclusive);
        }

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "student")
            .ThenByDescending(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .Select(x => new ListBlacklistEntriesQueryDto
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.Firstname + " " + x.Student.Lastname,
                StudentEmail = x.Student.Email,
                CurrentRoomNumber = ctx.Contracts
                    .Where(c => c.StudentId == x.StudentId && c.Status == ContractStatus.Active)
                    .Select(c => c.Room.RoomNumber)
                    .FirstOrDefault(),
                Category = x.Category,
                Reason = x.Reason,
                AddedAtUtc = x.CreatedAtUtc,
                AddedByName = x.AddedByUser == null ? null : x.AddedByUser.Firstname + " " + x.AddedByUser.Lastname,
                IsActive = x.LiftedAtUtc == null,
                LiftedAtUtc = x.LiftedAtUtc,
                LiftedByName = x.LiftedByUser == null ? null : x.LiftedByUser.Firstname + " " + x.LiftedByUser.Lastname,
                LiftNote = x.LiftNote
            });

        return await PageResult<ListBlacklistEntriesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
