using FluentValidation.TestHelper;
using StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;
using StudentHotel.Application.Modules.Finance.Payments.Commands.MarkAsPaid;
using StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;
using StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;
using StudentHotel.Application.Modules.Finance.Payments.Queries.List;
using StudentHotel.Domain.Entities.Finance;

namespace StudentHotel.Tests.PaymentTests.UnitTests;

/// <summary>
/// Input checks for the payment commands and queries (story #11).
/// The handlers are tested in StripePaymentUnitTests and MarkAsPaidAndIsPaidUnitTests.
/// </summary>
public class PaymentValidatorUnitTests
{
    // === Start Stripe checkout ===

    [Fact]
    public void StartCheckout_ChargeChosen_HasNoErrors()
    {
        new StartStripeCheckoutCommandValidator()
            .TestValidate(new StartStripeCheckoutCommand { MonthlyChargeId = 1 })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void StartCheckout_NoCharge_HasError()
    {
        new StartStripeCheckoutCommandValidator()
            .TestValidate(new StartStripeCheckoutCommand { MonthlyChargeId = 0 })
            .ShouldHaveValidationErrorFor(x => x.MonthlyChargeId);
    }

    // === Confirm Stripe payment ===

    [Fact]
    public void Confirm_CheckoutSessionId_HasNoErrors()
    {
        new ConfirmStripePaymentCommandValidator()
            .TestValidate(new ConfirmStripePaymentCommand { SessionId = "cs_test_a1B2c3" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]           // missing
    [InlineData("pi_test_1")]  // a PaymentIntent id, not a Checkout Session id
    [InlineData("hello")]
    public void Confirm_NotASessionId_HasError(string sessionId)
    {
        new ConfirmStripePaymentCommandValidator()
            .TestValidate(new ConfirmStripePaymentCommand { SessionId = sessionId })
            .ShouldHaveValidationErrorFor(x => x.SessionId);
    }

    [Fact]
    public void Confirm_SessionIdTooLong_HasError()
    {
        string tooLong = "cs_" + new string('x', PaymentEntity.Constraints.StripeIdMaxLength);

        new ConfirmStripePaymentCommandValidator()
            .TestValidate(new ConfirmStripePaymentCommand { SessionId = tooLong })
            .ShouldHaveValidationErrorFor(x => x.SessionId);
    }

    // === Mark as paid (cash, reception) ===

    [Fact]
    public void MarkAsPaid_ChargeAndNote_HasNoErrors()
    {
        new MarkChargeAsPaidCommandValidator()
            .TestValidate(new MarkChargeAsPaidCommand { MonthlyChargeId = 1, Note = "Receipt 0042" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void MarkAsPaid_NoCharge_HasError()
    {
        new MarkChargeAsPaidCommandValidator()
            .TestValidate(new MarkChargeAsPaidCommand { MonthlyChargeId = 0 })
            .ShouldHaveValidationErrorFor(x => x.MonthlyChargeId);
    }

    [Fact]
    public void MarkAsPaid_NoteTooLong_HasError()
    {
        new MarkChargeAsPaidCommandValidator()
            .TestValidate(new MarkChargeAsPaidCommand { MonthlyChargeId = 1, Note = new string('x', PaymentEntity.Constraints.NoteMaxLength + 1) })
            .ShouldHaveValidationErrorFor(x => x.Note);
    }

    // === "Is paid?" check for the kitchen ===

    [Theory]
    [InlineData(null, null)] // current month
    [InlineData(2026, 10)]
    public void IsPaid_StudentWithOrWithoutMonth_HasNoErrors(int? year, int? month)
    {
        new IsStudentPaidQueryValidator()
            .TestValidate(new IsStudentPaidQuery { StudentId = 5, Year = year, Month = month })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void IsPaid_NoStudent_HasError()
    {
        new IsStudentPaidQueryValidator()
            .TestValidate(new IsStudentPaidQuery { StudentId = 0 })
            .ShouldHaveValidationErrorFor(x => x.StudentId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void IsPaid_MonthOutOfRange_HasError(int month)
    {
        new IsStudentPaidQueryValidator()
            .TestValidate(new IsStudentPaidQuery { StudentId = 5, Year = 2026, Month = month })
            .ShouldHaveValidationErrorFor(x => x.Month);
    }

    [Fact]
    public void IsPaid_YearBefore2020_HasError()
    {
        new IsStudentPaidQueryValidator()
            .TestValidate(new IsStudentPaidQuery { StudentId = 5, Year = 2019, Month = 1 })
            .ShouldHaveValidationErrorFor(x => x.Year);
    }

    [Theory]
    [InlineData(2026, null)] // year without month
    [InlineData(null, 10)]   // month without year
    public void IsPaid_OnlyYearOrOnlyMonth_HasError(int? year, int? month)
    {
        new IsStudentPaidQueryValidator()
            .TestValidate(new IsStudentPaidQuery { StudentId = 5, Year = year, Month = month })
            .ShouldHaveValidationErrorFor(nameof(IsStudentPaidQuery.Month));
    }

    // === Payments list filter ===

    [Fact]
    public void List_DateToBeforeDateFrom_HasError()
    {
        new ListPaymentsQueryValidator()
            .TestValidate(new ListPaymentsQuery { DateFrom = new DateOnly(2026, 10, 10), DateTo = new DateOnly(2026, 10, 9) })
            .ShouldHaveValidationErrorFor(x => x.DateTo);
    }

    [Fact]
    public void List_SameDayOrOnlyOneDate_HasNoErrors()
    {
        var validator = new ListPaymentsQueryValidator();

        validator.TestValidate(new ListPaymentsQuery { DateFrom = new DateOnly(2026, 10, 10), DateTo = new DateOnly(2026, 10, 10) })
            .ShouldNotHaveAnyValidationErrors();
        validator.TestValidate(new ListPaymentsQuery { DateTo = new DateOnly(2026, 10, 9) })
            .ShouldNotHaveAnyValidationErrors();
    }
}
