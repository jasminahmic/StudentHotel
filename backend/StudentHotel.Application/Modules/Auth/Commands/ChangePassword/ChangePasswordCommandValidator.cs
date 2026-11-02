using System.Text.RegularExpressions;

namespace StudentHotel.Application.Modules.Auth.Commands.ChangePassword;

/// <summary>
/// The new password follows the same rules as on activation (ActivateAccountCommandValidator).
/// </summary>
public sealed class ChangePasswordCommandValidator
    : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        const int min = StudentHotelUserEntity.Constraints.PasswordMinLength;
        const int max = StudentHotelUserEntity.Constraints.PasswordMaxLength;

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.")
            .MaximumLength(max);

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(min).WithMessage($"Password must be at least {min} characters long.")
            .MaximumLength(max).WithMessage($"Password can be at most {max} characters long.")
            .Must(v => Regex.IsMatch(v, StudentHotelUserEntity.Constraints.PasswordPattern))
                .WithMessage("Password must contain at least one letter and one digit.")
            .NotEqual(x => x.CurrentPassword).WithMessage("The new password must be different from the current one.");

        RuleFor(x => x.RefreshToken)
            .MaximumLength(500);
    }
}
