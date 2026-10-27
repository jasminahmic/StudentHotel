namespace StudentHotel.Application.Modules.Identity.Users.Queries.GetById;

public class GetUserByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetUserByIdQuery, GetUserByIdQueryDto>
{
    public async Task<GetUserByIdQueryDto> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await ctx.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (user is null)
        {
            throw new StudentHotelNotFoundException($"User with Id {request.Id} not found.");
        }

        // Mapped in memory, so GetRole() can be used
        return new GetUserByIdQueryDto
        {
            Id = user.Id,
            Firstname = user.Firstname,
            Lastname = user.Lastname,
            Email = user.Email,
            Role = user.GetRole(),
            IsEnabled = user.IsEnabled,
            ActivatedAtUtc = user.ActivatedAtUtc,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }
}
