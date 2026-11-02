namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Lift;

public sealed class LiftBlacklistEntryCommandValidator
    : AbstractValidator<LiftBlacklistEntryCommand>
{
    public LiftBlacklistEntryCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Note)
            .MaximumLength(BlacklistEntryEntity.Constraints.LiftNoteMaxLength)
                .WithMessage($"Note can be at most {BlacklistEntryEntity.Constraints.LiftNoteMaxLength} characters long.");
    }
}
