using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Finance.Payments.Commands.MarkAsPaid;
using StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Tests.PaymentTests.UnitTests;

public class MarkAsPaidAndIsPaidUnitTests
{
    private static readonly StudentHotelUserEntity Receptionist = new() { Id = 99, IsReceptionist = true };

    // === Reception "mark as paid" ===

    [Fact]
    public async Task MarkAsPaid_UnpaidCharge_SavesCashPaymentByReceptionist()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var handler = new MarkChargeAsPaidCommandHandler(data.Context, data.LoggedInAs(Receptionist), data.Clock);

        // Act
        await handler.Handle(new MarkChargeAsPaidCommand { MonthlyChargeId = data.Charge.Id, Note = "  Receipt 17  " }, CancellationToken.None);

        // Assert
        var payment = await data.Context.Payments.SingleAsync();
        Assert.Equal(PaymentMethod.Cash, payment.Method);
        Assert.Equal(150m, payment.Amount);
        Assert.Equal(Receptionist.Id, payment.RecordedByUserId);
        Assert.Equal("Receipt 17", payment.Note);
        Assert.Null(payment.StripeSessionId);

        var charge = await data.Context.MonthlyCharges.SingleAsync(x => x.Id == data.Charge.Id);
        Assert.Equal(ChargeStatus.Paid, charge.Status);
        Assert.Equal(payment.PaidAtUtc, charge.PaidAtUtc);
    }

    [Fact]
    public async Task MarkAsPaid_PaidCharge_ThrowsAlreadyPaid()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var handler = new MarkChargeAsPaidCommandHandler(data.Context, data.LoggedInAs(Receptionist), data.Clock);
        await handler.Handle(new MarkChargeAsPaidCommand { MonthlyChargeId = data.Charge.Id }, CancellationToken.None);

        // Act + Assert: a charge is never paid twice by hand
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            handler.Handle(new MarkChargeAsPaidCommand { MonthlyChargeId = data.Charge.Id }, CancellationToken.None));
        Assert.Equal("payments.already_paid", ex.Code);
        Assert.Equal(1, await data.Context.Payments.CountAsync());
    }

    [Fact]
    public async Task MarkAsPaid_UnknownCharge_ThrowsNotFound()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var handler = new MarkChargeAsPaidCommandHandler(data.Context, data.LoggedInAs(Receptionist), data.Clock);

        // Act + Assert
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() =>
            handler.Handle(new MarkChargeAsPaidCommand { MonthlyChargeId = 12345 }, CancellationToken.None));
    }

    // === Kitchen "is paid?" ===

    [Fact]
    public async Task IsPaid_CurrentMonth_FollowsChargeStatus()
    {
        // Arrange: the fake clock is in October 2026
        using var data = await PaymentTestData.CreateAsync();
        var handler = new IsStudentPaidQueryHandler(data.Context, data.Clock);
        var query = new IsStudentPaidQuery { StudentId = data.Student.Id };

        // Act
        var before = await handler.Handle(query, CancellationToken.None);
        data.Charge.MarkAsPaid(DateTime.UtcNow);
        await data.Context.SaveChangesAsync();
        var after = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal((2026, 10), (before.Year, before.Month));
        Assert.True(before.HasCharge);
        Assert.False(before.IsPaid);
        Assert.True(after.IsPaid);
    }

    [Fact]
    public async Task IsPaid_MonthWithoutCharge_IsNotPaid()
    {
        // Arrange
        using var data = await PaymentTestData.CreateAsync();
        var handler = new IsStudentPaidQueryHandler(data.Context, data.Clock);

        // Act
        var result = await handler.Handle(new IsStudentPaidQuery { StudentId = data.Student.Id, Year = 2026, Month = 11 }, CancellationToken.None);

        // Assert
        Assert.False(result.HasCharge);
        Assert.False(result.IsPaid);
    }
}
