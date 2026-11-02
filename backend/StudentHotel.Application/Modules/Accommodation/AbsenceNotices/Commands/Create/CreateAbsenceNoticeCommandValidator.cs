namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.Create;

/// <summary>
/// Checks the input only. Rules that need the database (active contract,
/// overlapping notices) are checked in the handler.
/// </summary>
public sealed class CreateAbsenceNoticeCommandValidator
    : AbstractValidator<CreateAbsenceNoticeCommand>
{
    public CreateAbsenceNoticeCommandValidator(TimeProvider clock)
    {
        // "Today" is read when the rule runs, not when the validator is created
        RuleFor(x => x.LeaveDate)
            .Must(d => d >= Today(clock))
                .WithMessage("Leave date cannot be in the past.")
            .Must(d => d <= Today(clock).AddDays(AbsenceNoticeEntity.Constraints.LeaveDateMaxDaysInFuture))
                .WithMessage($"Leave date can be at most {AbsenceNoticeEntity.Constraints.LeaveDateMaxDaysInFuture} days in the future.");

        RuleFor(x => x.ReturnDate)
            .GreaterThan(x => x.LeaveDate)
                .WithMessage("Return date must be after the leave date.")
            .Must((cmd, d) => d <= cmd.LeaveDate.AddDays(AbsenceNoticeEntity.Constraints.MaxDurationDays))
                .WithMessage($"An absence can last at most {AbsenceNoticeEntity.Constraints.MaxDurationDays} days.");

        RuleFor(x => x.Note)
            .MaximumLength(AbsenceNoticeEntity.Constraints.NoteMaxLength).WithMessage($"Note can be at most {AbsenceNoticeEntity.Constraints.NoteMaxLength} characters long.");
    }

    private static DateOnly Today(TimeProvider clock) =>
        DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
