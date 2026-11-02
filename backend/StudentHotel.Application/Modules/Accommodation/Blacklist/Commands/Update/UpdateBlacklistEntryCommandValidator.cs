namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Update;

public sealed class UpdateBlacklistEntryCommandValidator
    : AbstractValidator<UpdateBlacklistEntryCommand>
{
    public UpdateBlacklistEntryCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Category is not valid.");

        RuleFor(x => x.Reason).ValidBlacklistReason();
    }
}
