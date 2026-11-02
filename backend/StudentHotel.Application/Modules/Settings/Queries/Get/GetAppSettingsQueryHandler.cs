namespace StudentHotel.Application.Modules.Settings.Queries.Get;

public sealed class GetAppSettingsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAppSettingsQuery, GetAppSettingsQueryDto>
{
    public async Task<GetAppSettingsQueryDto> Handle(GetAppSettingsQuery request, CancellationToken ct)
    {
        // The table has a single row (seeded); without it the settings page cannot work
        var settings = await ctx.AppSettings
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new GetAppSettingsQueryDto
            {
                MonthlyPrice = x.MonthlyPrice,
                DueDay = x.DueDay,
                ModifiedAtUtc = x.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        return settings ?? throw new StudentHotelNotFoundException("The settings are missing.");
    }
}
