namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

/// <summary>
/// Checks the input only. Charges can be generated for past months
/// (e.g. a month that was forgotten) and at most one month ahead.
/// </summary>
public sealed class GenerateMonthlyChargesCommandValidator
    : AbstractValidator<GenerateMonthlyChargesCommand>
{
    public GenerateMonthlyChargesCommandValidator(TimeProvider clock)
    {
        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12.");

        RuleFor(x => x.Year)
            .GreaterThanOrEqualTo(MonthlyChargeEntity.Constraints.MinYear)
                .WithMessage($"Year cannot be before {MonthlyChargeEntity.Constraints.MinYear}.");

        RuleFor(x => x)
            .Must(x => !IsTooFarAhead(x, clock))
                .WithName(nameof(GenerateMonthlyChargesCommand.Month))
                .WithMessage($"Charges can be generated at most {MonthlyChargeEntity.Constraints.MaxMonthsAhead} month(s) ahead.")
            .When(x => x.Month is >= 1 and <= 12 && x.Year is >= MonthlyChargeEntity.Constraints.MinYear and <= 9999);
    }

    private static bool IsTooFarAhead(GenerateMonthlyChargesCommand x, TimeProvider clock)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var latest = new DateOnly(today.Year, today.Month, 1).AddMonths(MonthlyChargeEntity.Constraints.MaxMonthsAhead);

        return new DateOnly(x.Year, x.Month, 1) > latest;
    }
}
