namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Create;

/// <summary>
/// Checks the input only. Rules that need the database (the user is a student,
/// one active entry per student) are checked in the handler.
/// </summary>
public sealed class CreateBlacklistEntryCommandValidator
    : AbstractValidator<CreateBlacklistEntryCommand>
{
    public CreateBlacklistEntryCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Student is required.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Category is not valid.");

        RuleFor(x => x.Reason).ValidBlacklistReason();
    }
}
