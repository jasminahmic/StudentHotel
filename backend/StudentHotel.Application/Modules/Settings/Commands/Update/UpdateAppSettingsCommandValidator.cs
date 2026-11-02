namespace StudentHotel.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommandValidator
    : AbstractValidator<UpdateAppSettingsCommand>
{
    public UpdateAppSettingsCommandValidator()
    {
        const decimal min = AppSettingsEntity.Constraints.MonthlyPriceMin;
        const decimal max = AppSettingsEntity.Constraints.MonthlyPriceMax;

        RuleFor(x => x.MonthlyPrice)
            .InclusiveBetween(min, max).WithMessage($"Monthly price must be between {min} and {max}.")
            // Money has at most 2 decimals (the column is decimal(18,2))
            .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("Monthly price can have at most 2 decimals.");

        RuleFor(x => x.DueDay)
            .InclusiveBetween(AppSettingsEntity.Constraints.DueDayMin, AppSettingsEntity.Constraints.DueDayMax)
                .WithMessage($"Due day must be between {AppSettingsEntity.Constraints.DueDayMin} and {AppSettingsEntity.Constraints.DueDayMax}.");
    }
}
