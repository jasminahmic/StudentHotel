namespace StudentHotel.Application.Modules.Dashboard.Queries.Charts;

public sealed class GetDashboardChartsQueryValidator : AbstractValidator<GetDashboardChartsQuery>
{
    public GetDashboardChartsQueryValidator()
    {
        RuleFor(x => x.Months)
            .InclusiveBetween(GetDashboardChartsQuery.MinMonths, GetDashboardChartsQuery.MaxMonths)
            .WithMessage($"Months must be between {GetDashboardChartsQuery.MinMonths} and {GetDashboardChartsQuery.MaxMonths}.");
    }
}
