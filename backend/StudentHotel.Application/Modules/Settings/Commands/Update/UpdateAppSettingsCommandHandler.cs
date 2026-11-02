namespace StudentHotel.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateAppSettingsCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAppSettingsCommand request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(ct);

        // Normally the seeder creates the single row; if it is missing, the first save creates it
        if (settings is null)
        {
            settings = new AppSettingsEntity();
            ctx.AppSettings.Add(settings);
        }

        settings.MonthlyPrice = request.MonthlyPrice;
        settings.DueDay = request.DueDay;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
