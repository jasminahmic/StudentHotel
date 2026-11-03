namespace StudentHotel.Application.Modules.Jobs.Queries.ListRuns;

public sealed class ListJobRunsQueryValidator : AbstractValidator<ListJobRunsQuery>
{
    public ListJobRunsQueryValidator()
    {
        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom)
                .WithMessage("'Date to' cannot be before 'date from'.")
            .When(x => x.DateFrom is not null && x.DateTo is not null);
    }
}
