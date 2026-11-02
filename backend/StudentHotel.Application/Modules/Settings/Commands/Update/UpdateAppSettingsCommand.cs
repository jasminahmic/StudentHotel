namespace StudentHotel.Application.Modules.Settings.Commands.Update;

/// <summary>
/// Admin changes the hotel settings. Only charges created after the change use the new values.
/// </summary>
public sealed class UpdateAppSettingsCommand : IRequest<Unit>
{
    public required decimal MonthlyPrice { get; init; }
    public required int DueDay { get; init; }
}
