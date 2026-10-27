namespace StudentHotel.Application.Modules.Identity.Users.Queries.EmailExists;

public sealed class EmailExistsQueryValidator
    : AbstractValidator<EmailExistsQuery>
{
    public EmailExistsQueryValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail is required.")
            .MaximumLength(StudentHotelUserEntity.Constraints.EmailMaxLength);
    }
}
