using Microsoft.Extensions.Options;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Finance.Payments;
using StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;
using StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Shared.Options;

namespace StudentHotel.Tests.PaymentTests.UnitTests;

public class StripePaymentUnitTests
{
    private static readonly IOptions<StripeOptions> StripeOptions =
        Options.Create(new StripeOptions { ReturnBaseUrl = "http://localhost:4200/" });

    // === Start checkout ===

    [Fact]
    public async Task StartCheckout_OwnUnpaidCharge_SendsChargeToStripe()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var handler = new StartStripeCheckoutCommandHandler(data.Context, data.LoggedInAs(data.Student), data.Stripe, StripeOptions);

        // Act
        var result = await handler.Handle(new StartStripeCheckoutCommand { MonthlyChargeId = data.Charge.Id }, CancellationToken.None);

        // Assert: the amount comes from the charge in the database, not from the client
        Assert.Equal("https://checkout.stripe.com/c/pay/cs_test_1", result.CheckoutUrl);
        var request = data.Stripe.LastRequest!;
        Assert.Equal(data.Charge.Id, request.MonthlyChargeId);
        Assert.Equal(150m, request.Amount);
        Assert.Equal("student@studenthotel.local", request.CustomerEmail);
        Assert.Equal("http://localhost:4200/student/charges?payment=success&session_id={CHECKOUT_SESSION_ID}", request.SuccessUrl);
    }

    [Fact]
    public async Task StartCheckout_OtherStudentsCharge_ThrowsNotFound()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var handler = new StartStripeCheckoutCommandHandler(data.Context, data.LoggedInAs(data.Student), data.Stripe, StripeOptions);

        // Act + Assert: a student cannot pay (or even see) someone else's charge
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() =>
            handler.Handle(new StartStripeCheckoutCommand { MonthlyChargeId = data.OtherStudentsCharge.Id }, CancellationToken.None));
        Assert.Null(data.Stripe.LastRequest);
    }

    [Fact]
    public async Task StartCheckout_PaidCharge_ThrowsAlreadyPaid()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        data.Charge.MarkAsPaid(DateTime.UtcNow);
        await data.Context.SaveChangesAsync();
        var handler = new StartStripeCheckoutCommandHandler(data.Context, data.LoggedInAs(data.Student), data.Stripe, StripeOptions);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            handler.Handle(new StartStripeCheckoutCommand { MonthlyChargeId = data.Charge.Id }, CancellationToken.None));
        Assert.Equal("payments.already_paid", ex.Code);
    }

    [Fact]
    public async Task StartCheckout_StripeNotConfigured_ThrowsNotConfigured()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        data.Stripe.IsConfigured = false;
        var handler = new StartStripeCheckoutCommandHandler(data.Context, data.LoggedInAs(data.Student), data.Stripe, StripeOptions);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            handler.Handle(new StartStripeCheckoutCommand { MonthlyChargeId = data.Charge.Id }, CancellationToken.None));
        Assert.Equal("payments.not_configured", ex.Code);
    }

    // === Confirm (student is back from Stripe) ===

    [Fact]
    public async Task Confirm_PaidSession_SavesPaymentAndMarksChargePaid()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        data.Stripe.Session = PaymentTestData.PaidSession(data.Charge.Id);
        var handler = ConfirmHandler(data);

        // Act
        var result = await handler.Handle(new ConfirmStripePaymentCommand { SessionId = "cs_test_1" }, CancellationToken.None);

        // Assert
        Assert.True(result.IsPaid);
        var payment = await data.Context.Payments.SingleAsync();
        Assert.Equal(PaymentMethod.Stripe, payment.Method);
        Assert.Equal(150m, payment.Amount);
        Assert.Equal("cs_test_1", payment.StripeSessionId);
        Assert.Equal("pi_test_1", payment.StripePaymentIntentId);

        var charge = await data.Context.MonthlyCharges.SingleAsync(x => x.Id == data.Charge.Id);
        Assert.Equal(ChargeStatus.Paid, charge.Status);
        Assert.Equal(data.Clock.GetUtcNow().UtcDateTime, charge.PaidAtUtc);
    }

    [Fact]
    public async Task Confirm_SessionNotPaid_SavesNothing()
    {
        // Arrange: the student left Stripe's page without paying
        using var data = await PaymentTestData.CreateAsync();
        data.Stripe.Session = PaymentTestData.PaidSession(data.Charge.Id) with { IsPaid = false };
        var handler = ConfirmHandler(data);

        // Act
        var result = await handler.Handle(new ConfirmStripePaymentCommand { SessionId = "cs_test_1" }, CancellationToken.None);

        // Assert
        Assert.False(result.IsPaid);
        Assert.Empty(await data.Context.Payments.ToListAsync());
        Assert.Equal(ChargeStatus.Unpaid, (await data.Context.MonthlyCharges.SingleAsync(x => x.Id == data.Charge.Id)).Status);
    }

    [Fact]
    public async Task Confirm_OtherStudentsSession_ThrowsNotFound()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        data.Stripe.Session = PaymentTestData.PaidSession(data.OtherStudentsCharge.Id);
        var handler = ConfirmHandler(data);

        // Act + Assert
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() =>
            handler.Handle(new ConfirmStripePaymentCommand { SessionId = "cs_test_1" }, CancellationToken.None));
    }

    // === Recorder (shared by the return page and the webhook) ===

    [Fact]
    public async Task Record_SameSessionTwice_SavesOnePayment()
    {
        // Arrange: the return page and the webhook both report the same payment
        using var data = await PaymentTestData.CreateAsync();
        var recorder = new StripePaymentRecorder(data.Context, data.Clock);
        var session = PaymentTestData.PaidSession(data.Charge.Id);

        // Act
        var first = await recorder.RecordAsync(session, CancellationToken.None);
        var second = await recorder.RecordAsync(session, CancellationToken.None);

        // Assert
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(1, await data.Context.Payments.CountAsync());
    }

    [Fact]
    public async Task Record_WrongAmount_ThrowsAndLeavesChargeUnpaid()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var recorder = new StripePaymentRecorder(data.Context, data.Clock);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            recorder.RecordAsync(PaymentTestData.PaidSession(data.Charge.Id, amount: 1m), CancellationToken.None));
        Assert.Equal("payments.amount_mismatch", ex.Code);
        Assert.Empty(await data.Context.Payments.ToListAsync());
        Assert.Equal(ChargeStatus.Unpaid, (await data.Context.MonthlyCharges.SingleAsync(x => x.Id == data.Charge.Id)).Status);
    }

    [Fact]
    public async Task Record_ChargeAlreadyPaidInCash_KeepsFirstPaymentDateButSavesStripePayment()
    {
        // Arrange: reception marked a cash payment while the student was paying online
        using var data = await PaymentTestData.CreateAsync();
        var cashPaidAt = new DateTime(2026, 10, 5, 9, 0, 0, DateTimeKind.Utc);
        data.Charge.MarkAsPaid(cashPaidAt);
        await data.Context.SaveChangesAsync();
        var recorder = new StripePaymentRecorder(data.Context, data.Clock);

        // Act
        await recorder.RecordAsync(PaymentTestData.PaidSession(data.Charge.Id), CancellationToken.None);

        // Assert: the money Stripe took is saved (so it can be refunded), the charge keeps its date
        Assert.Equal(1, await data.Context.Payments.CountAsync(x => x.Method == PaymentMethod.Stripe));
        Assert.Equal(cashPaidAt, (await data.Context.MonthlyCharges.SingleAsync(x => x.Id == data.Charge.Id)).PaidAtUtc);
    }

    private static ConfirmStripePaymentCommandHandler ConfirmHandler(PaymentTestData data) =>
        new(data.Context, data.LoggedInAs(data.Student), data.Stripe, new StripePaymentRecorder(data.Context, data.Clock));
}
