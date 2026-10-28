namespace StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveOut;

/// <summary>
/// Checks the input only. "Not before the move-in date" needs the contract,
/// so it is checked in the handler.
/// </summary>
public sealed class MoveOutCommandValidator
    : AbstractValidator<MoveOutCommand>
{
    public MoveOutCommandValidator(TimeProvider clock)
    {
        RuleFor(x => x.ContractId)
            .GreaterThan(0).WithMessage("Contract is required.");

        // The bed is freed right away, so a move-out cannot be in the future
        RuleFor(x => x.EndDate)
            .Must(d => d <= Today(clock))
                .WithMessage("Move-out date cannot be in the future.")
            .Must(d => d >= Today(clock).AddDays(-ContractEntity.Constraints.EndDateMaxDaysInPast))
                .WithMessage($"Move-out date can be at most {ContractEntity.Constraints.EndDateMaxDaysInPast} days in the past.");

        RuleFor(x => x.Note)
            .MaximumLength(ContractEntity.Constraints.NoteMaxLength).WithMessage($"Note can be at most {ContractEntity.Constraints.NoteMaxLength} characters long.");
    }

    private static DateOnly Today(TimeProvider clock) =>
        DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
