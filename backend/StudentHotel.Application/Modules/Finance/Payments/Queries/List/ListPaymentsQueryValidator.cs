namespace StudentHotel.Application.Modules.Finance.Payments.Queries.List;

public sealed class ListPaymentsQueryValidator : AbstractValidator<ListPaymentsQuery>
{
    public ListPaymentsQueryValidator()
    {
        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom)
                .WithMessage("'Date to' cannot be before 'date from'.")
            .When(x => x.DateFrom is not null && x.DateTo is not null);
    }
}
