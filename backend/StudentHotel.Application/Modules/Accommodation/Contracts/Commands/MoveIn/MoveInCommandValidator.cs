namespace StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;

/// <summary>
/// Checks the input only. Rules that need the database (free bed, one active
/// contract per student) are checked in the handler.
/// </summary>
public sealed class MoveInCommandValidator
    : AbstractValidator<MoveInCommand>
{
    public MoveInCommandValidator(TimeProvider clock)
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Student is required.");

        RuleFor(x => x.RoomId)
            .GreaterThan(0).WithMessage("Room is required.");

        // "Today" is read when the rule runs, not when the validator is created
        RuleFor(x => x.StartDate)
            .Must(d => d >= Today(clock).AddDays(-ContractEntity.Constraints.StartDateMaxDaysInPast))
                .WithMessage($"Move-in date can be at most {ContractEntity.Constraints.StartDateMaxDaysInPast} days in the past.")
            .Must(d => d <= Today(clock).AddDays(ContractEntity.Constraints.StartDateMaxDaysInFuture))
                .WithMessage($"Move-in date can be at most {ContractEntity.Constraints.StartDateMaxDaysInFuture} days in the future.");

        RuleFor(x => x.PlannedEndDate)
            .GreaterThan(x => x.StartDate)
                .WithMessage("Planned end date must be after the move-in date.")
            .Must((cmd, end) => end <= cmd.StartDate.AddMonths(ContractEntity.Constraints.MaxDurationMonths))
                .WithMessage($"A contract can last at most {ContractEntity.Constraints.MaxDurationMonths} months.");

        RuleFor(x => x.Note)
            .MaximumLength(ContractEntity.Constraints.NoteMaxLength).WithMessage($"Note can be at most {ContractEntity.Constraints.NoteMaxLength} characters long.");
    }

    private static DateOnly Today(TimeProvider clock) =>
        DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
