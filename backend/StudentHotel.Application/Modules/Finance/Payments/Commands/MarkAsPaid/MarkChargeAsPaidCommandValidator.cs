namespace StudentHotel.Application.Modules.Finance.Payments.Commands.MarkAsPaid;

public sealed class MarkChargeAsPaidCommandValidator : AbstractValidator<MarkChargeAsPaidCommand>
{
    public MarkChargeAsPaidCommandValidator()
    {
        RuleFor(x => x.MonthlyChargeId)
            .GreaterThan(0).WithMessage("Choose a charge.");

        RuleFor(x => x.Note)
            .MaximumLength(PaymentEntity.Constraints.NoteMaxLength)
                .WithMessage($"Note can be at most {PaymentEntity.Constraints.NoteMaxLength} characters.");
    }
}
