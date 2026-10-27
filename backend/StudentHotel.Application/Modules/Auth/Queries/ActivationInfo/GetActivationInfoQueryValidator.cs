namespace StudentHotel.Application.Modules.Auth.Queries.ActivationInfo;

public sealed class GetActivationInfoQueryValidator
    : AbstractValidator<GetActivationInfoQuery>
{
    public GetActivationInfoQueryValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.")
            .MaximumLength(200);
    }
}
