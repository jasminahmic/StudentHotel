using System.Linq.Expressions;

namespace StudentHotel.Application.Modules.Identity.Users.Queries.List;

public sealed class ListUsersQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListUsersQuery, PageResult<ListUsersQueryDto>>
{
    // Columns the client may sort by (names match the table columns in the frontend).
    // Role and status are sorted by their number (the same order as in the enums).
    private static readonly Dictionary<string, Expression<Func<StudentHotelUserEntity, object>>> SortColumns =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = x => x.Firstname + " " + x.Lastname,
            ["email"] = x => x.Email,
            ["role"] = x => x.IsAdmin ? 1 : x.IsReceptionist ? 2 : x.IsStudent ? 3 : x.IsKitchenStaff ? 4 : 5,
            ["status"] = x => !x.IsEnabled ? 3 : x.ActivatedAtUtc == null ? 2 : 1,
            ["createdAtUtc"] = x => x.CreatedAtUtc,
        };

    public async Task<PageResult<ListUsersQueryDto>> Handle(
        ListUsersQuery request, CancellationToken ct)
    {
        var q = ctx.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(x => x.Firstname.ToLower().Contains(search)
                          || x.Lastname.ToLower().Contains(search)
                          || x.Email.Contains(search)); // e-mails are stored in lower case
        }

        q = request.Role switch
        {
            UserRole.Admin => q.Where(x => x.IsAdmin),
            UserRole.Receptionist => q.Where(x => x.IsReceptionist),
            UserRole.Student => q.Where(x => x.IsStudent),
            UserRole.KitchenStaff => q.Where(x => x.IsKitchenStaff),
            _ => q
        };

        q = request.Status switch
        {
            UserStatus.Active => q.Where(x => x.IsEnabled && x.ActivatedAtUtc != null),
            UserStatus.PendingActivation => q.Where(x => x.IsEnabled && x.ActivatedAtUtc == null),
            UserStatus.Disabled => q.Where(x => !x.IsEnabled),
            _ => q
        };

        // Id is unique, so ThenBy gives a stable order between pages
        var projectedQuery = q
            .SortByColumn(request.SortBy, request.SortDescending, SortColumns, defaultColumn: "name")
            .ThenBy(x => x.Id)
            .Select(x => new ListUsersQueryDto
            {
                Id = x.Id,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Email = x.Email,
                Role = x.IsAdmin ? UserRole.Admin
                     : x.IsReceptionist ? UserRole.Receptionist
                     : x.IsStudent ? UserRole.Student
                     : x.IsKitchenStaff ? UserRole.KitchenStaff
                     : null,
                Status = !x.IsEnabled ? UserStatus.Disabled
                       : x.ActivatedAtUtc == null ? UserStatus.PendingActivation
                       : UserStatus.Active,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListUsersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
