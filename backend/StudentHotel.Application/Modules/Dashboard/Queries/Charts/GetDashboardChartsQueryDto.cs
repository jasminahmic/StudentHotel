namespace StudentHotel.Application.Modules.Dashboard.Queries.Charts;

public sealed class GetDashboardChartsQueryDto
{
    public required DateOnly Today { get; init; }

    /// <summary>One row per month, oldest first; the last row is the current month.</summary>
    public required List<ChartMonthDto> Months { get; init; }

    /// <summary>Beds in active rooms today (the line "beds now" on the occupancy chart).</summary>
    public required int TotalBedsNow { get; init; }

    /// <summary>Payments received from the 1st of the first month until now, by method.</summary>
    public required ChartPaymentMethodsDto PaymentMethods { get; init; }

    /// <summary>Active rooms grouped by floor (lowest floor first), today.</summary>
    public required List<ChartFloorDto> Floors { get; init; }
}

public sealed class ChartMonthDto
{
    public required int Year { get; init; }
    public required int Month { get; init; }

    /// <summary>Sum of this month's charges that are paid / still unpaid (KM).</summary>
    public required decimal PaidAmount { get; init; }
    public required decimal UnpaidAmount { get; init; }

    /// <summary>Students living here on the last day of the month (today for the current month).</summary>
    public required int Residents { get; init; }
}

public sealed class ChartPaymentMethodsDto
{
    public required int StripeCount { get; init; }
    public required decimal StripeAmount { get; init; }
    public required int CashCount { get; init; }
    public required decimal CashAmount { get; init; }
}

public sealed class ChartFloorDto
{
    public required int Floor { get; init; }
    public required int TotalBeds { get; init; }
    public required int OccupiedBeds { get; init; }
}
