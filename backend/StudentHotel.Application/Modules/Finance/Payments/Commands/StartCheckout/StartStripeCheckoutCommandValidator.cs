namespace StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;

public sealed class StartStripeCheckoutCommandValidator : AbstractValidator<StartStripeCheckoutCommand>
{
    public StartStripeCheckoutCommandValidator()
    {
        RuleFor(x => x.MonthlyChargeId)
            .GreaterThan(0).WithMessage("Choose a charge to pay.");
    }
}
