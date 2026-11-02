namespace StudentHotel.Application.Modules.Settings.Queries.Get;

/// <summary>
/// The hotel settings (monthly price, due day). Admin edits them; reception reads them.
/// </summary>
public sealed class GetAppSettingsQuery : IRequest<GetAppSettingsQueryDto>
{
}
