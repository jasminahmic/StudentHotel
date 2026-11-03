namespace StudentHotel.Application.Modules.Dashboard.Queries.Charts;

/// <summary>
/// Data for the dashboard charts (story #16): charges and occupancy per month for the
/// last N months (the current month included), payment methods in that period,
/// and occupancy per floor today.
/// </summary>
public sealed class GetDashboardChartsQuery : IRequest<GetDashboardChartsQueryDto>
{
    public const int DefaultMonths = 6;
    public const int MinMonths = 3;
    public const int MaxMonths = 12;

    /// <summary>How many months the charts show, ending with the current month.</summary>
    public int Months { get; init; } = DefaultMonths;
}
