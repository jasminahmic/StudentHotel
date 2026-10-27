namespace StudentHotel.Application.Modules.Identity.Users.Queries.EmailExists;

public sealed class EmailExistsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<EmailExistsQuery, bool>
{
    public async Task<bool> Handle(EmailExistsQuery request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        return await ctx.Users
            .AnyAsync(x => x.Email == email
                        && (request.ExcludeId == null || x.Id != request.ExcludeId), ct);
    }
}
