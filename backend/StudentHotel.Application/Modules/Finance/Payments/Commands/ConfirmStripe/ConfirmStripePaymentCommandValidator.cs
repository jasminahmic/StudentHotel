namespace StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;

public sealed class ConfirmStripePaymentCommandValidator : AbstractValidator<ConfirmStripePaymentCommand>
{
    public ConfirmStripePaymentCommandValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("Session id is required.")
            .MaximumLength(PaymentEntity.Constraints.StripeIdMaxLength)
                .WithMessage($"Session id can be at most {PaymentEntity.Constraints.StripeIdMaxLength} characters.")
            .Must(x => x.StartsWith("cs_")).WithMessage("This is not a Stripe Checkout Session id.");
    }
}
