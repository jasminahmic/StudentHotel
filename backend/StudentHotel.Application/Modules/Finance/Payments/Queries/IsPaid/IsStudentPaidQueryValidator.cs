namespace StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;

public sealed class IsStudentPaidQueryValidator : AbstractValidator<IsStudentPaidQuery>
{
    public IsStudentPaidQueryValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Student is required.");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12.")
            .When(x => x.Month is not null);

        RuleFor(x => x.Year)
            .GreaterThanOrEqualTo(MonthlyChargeEntity.Constraints.MinYear)
                .WithMessage($"Year cannot be before {MonthlyChargeEntity.Constraints.MinYear}.")
            .When(x => x.Year is not null);

        // Both or neither: a month without a year (or the other way round) is ambiguous
        RuleFor(x => x)
            .Must(x => (x.Year is null) == (x.Month is null))
                .WithName(nameof(IsStudentPaidQuery.Month))
                .WithMessage("Send both year and month, or neither for the current month.");
    }
}
