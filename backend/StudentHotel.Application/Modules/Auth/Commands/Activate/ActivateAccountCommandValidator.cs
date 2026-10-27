using System.Text.RegularExpressions;

namespace StudentHotel.Application.Modules.Auth.Commands.Activate;

public sealed class ActivateAccountCommandValidator
    : AbstractValidator<ActivateAccountCommand>
{
    public ActivateAccountCommandValidator()
    {
        const int min = StudentHotelUserEntity.Constraints.PasswordMinLength;
        const int max = StudentHotelUserEntity.Constraints.PasswordMaxLength;

        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.")
            .MaximumLength(200);

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(min).WithMessage($"Password must be at least {min} characters long.")
            .MaximumLength(max).WithMessage($"Password can be at most {max} characters long.")
            .Must(v => Regex.IsMatch(v, StudentHotelUserEntity.Constraints.PasswordPattern))
                .WithMessage("Password must contain at least one letter and one digit.");
    }
}
