namespace StudentHotel.Application.Modules.Identity.Users.Commands.Create;

public sealed class CreateUserCommandValidator
    : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        const int nameMax = StudentHotelUserEntity.Constraints.NameMaxLength;
        const int emailMax = StudentHotelUserEntity.Constraints.EmailMaxLength;

        // Checked trimmed, the same way the handler saves it
        RuleFor(x => x.Firstname)
            .Cascade(CascadeMode.Stop) // stop at first error, so Trim() never runs on null
            .NotEmpty().WithMessage("First name is required.")
            .Must(v => v.Trim().Length <= nameMax).WithMessage($"First name can be at most {nameMax} characters long.");

        RuleFor(x => x.Lastname)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Last name is required.")
            .Must(v => v.Trim().Length <= nameMax).WithMessage($"Last name can be at most {nameMax} characters long.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("E-mail is required.")
            .Must(v => v.Trim().Length <= emailMax).WithMessage($"E-mail can be at most {emailMax} characters long.")
            .EmailAddress().WithMessage("E-mail is not valid.");

        RuleFor(x => x.Role)
            .NotNull().WithMessage("Role is required.")
            .IsInEnum().WithMessage("Role is not valid.");
    }
}
