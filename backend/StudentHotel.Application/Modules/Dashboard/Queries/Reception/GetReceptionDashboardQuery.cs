namespace StudentHotel.Application.Modules.Dashboard.Queries.Reception;

/// <summary>
/// Everything the reception start page shows, in one request: beds, residents,
/// who is away, this month's charges, planned move-outs, blacklist and settings.
/// </summary>
public sealed class GetReceptionDashboardQuery : IRequest<GetReceptionDashboardQueryDto>
{
    /// <summary>Short lists (away now, planned move-outs) show at most this many rows.</summary>
    public const int ListSize = 5;

    /// <summary>"Planned move-outs" = planned end date within this many days from today.</summary>
    public const int MoveOutWindowDays = 30;
}
