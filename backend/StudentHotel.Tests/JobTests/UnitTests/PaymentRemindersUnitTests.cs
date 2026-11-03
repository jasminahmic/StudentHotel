using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Abstractions;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Shared.Options;

namespace StudentHotel.Tests.JobTests.UnitTests;

public class PaymentRemindersUnitTests : IDisposable
{
    // 20 Nov 2026: October (due 10 Oct) and November (due 10 Nov) are overdue
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 11, 20, 9, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly FakeEmailSender _email = new();

    public PaymentRemindersUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;
        _ctx = new DatabaseContext(options, _clock);
    }

    public void Dispose() => _ctx.Dispose();

    private SendPaymentRemindersCommandHandler Handler() => new(
        _ctx,
        new PaymentReminderMailer(_email, Options.Create(new EmailOptions
        {
            FromAddress = "no-reply@studenthotel.local",
            FromName = "StudentHotel",
            LinkBaseUrl = "http://localhost:4200"
        })),
        _clock,
        NullLogger<SendPaymentRemindersCommandHandler>.Instance);

    private async Task<ContractEntity> StudentWithContractAsync(string email)
    {
        var student = new StudentHotelUserEntity { Firstname = "Test", Lastname = "Student", Email = email, IsStudent = true };
        var room = new RoomEntity { RoomNumber = "R-" + email, Floor = 1, Capacity = 2, IsActive = true };
        _ctx.Users.Add(student);
        _ctx.Rooms.Add(room);
        await _ctx.SaveChangesAsync();

        var contract = new ContractEntity { StudentId = student.Id, RoomId = room.Id, StartDate = new DateOnly(2026, 10, 1), PlannedEndDate = new DateOnly(2027, 6, 30) };
        _ctx.Contracts.Add(contract);
        await _ctx.SaveChangesAsync();
        return contract;
    }

    private MonthlyChargeEntity Charge(int contractId, int month, ChargeStatus status = ChargeStatus.Unpaid, int dueDay = 10) => new()
    {
        ContractId = contractId,
        Year = 2026,
        Month = month,
        Amount = 150m,
        DueDate = new DateOnly(2026, month, dueDay),
        Status = status
    };

    private static Task<SendPaymentRemindersResultDto> Run(SendPaymentRemindersCommandHandler handler) =>
        handler.Handle(new SendPaymentRemindersCommand(), CancellationToken.None);

    [Fact]
    public async Task Handle_OneEmailPerStudent_ListsAllOverdueCharges()
    {
        // Arrange: one student owes October and November
        var contract = await StudentWithContractAsync("a@studenthotel.local");
        _ctx.MonthlyCharges.AddRange(Charge(contract.Id, 10), Charge(contract.Id, 11));
        await _ctx.SaveChangesAsync();

        // Act
        var result = await Run(Handler());

        // Assert
        Assert.Equal(1, result.EmailsSent);
        Assert.Equal(2, result.ChargesReminded);
        var mail = Assert.Single(_email.Sent);
        Assert.Equal("a@studenthotel.local", mail.To);
        Assert.Contains("oktobar 2026", mail.Body, StringComparison.OrdinalIgnoreCase); // October in Bosnian
        Assert.Contains("November 2026", mail.Body);
        Assert.All(await _ctx.MonthlyCharges.ToListAsync(), c =>
        {
            Assert.Equal(1, c.RemindersSent);
            Assert.Equal(_clock.GetUtcNow().UtcDateTime, c.LastReminderSentAtUtc);
        });
    }

    [Fact]
    public async Task Handle_PaidOrNotYetDue_NoEmail()
    {
        // Arrange: a paid charge, and one that is due later this month
        var contract = await StudentWithContractAsync("a@studenthotel.local");
        _ctx.MonthlyCharges.AddRange(
            Charge(contract.Id, 10, ChargeStatus.Paid),
            Charge(contract.Id, 11, dueDay: 25));
        await _ctx.SaveChangesAsync();

        // Act
        var result = await Run(Handler());

        // Assert
        Assert.Equal(0, result.EmailsSent);
        Assert.Empty(_email.Sent);
    }

    [Fact]
    public async Task Handle_RunAgain_WaitsSevenDaysBeforeNextReminder()
    {
        // Arrange
        var contract = await StudentWithContractAsync("a@studenthotel.local");
        _ctx.MonthlyCharges.Add(Charge(contract.Id, 10));
        await _ctx.SaveChangesAsync();
        var handler = Handler();
        await Run(handler);

        // Act + Assert: the next day -> nothing; 7 days later -> a second reminder
        _clock.Advance(TimeSpan.FromDays(1));
        Assert.Equal(0, (await Run(handler)).EmailsSent);

        _clock.Advance(TimeSpan.FromDays(6));
        Assert.Equal(1, (await Run(handler)).EmailsSent);

        Assert.Equal(2, _email.Sent.Count);
        Assert.Equal(2, (await _ctx.MonthlyCharges.SingleAsync()).RemindersSent);
    }

    [Fact]
    public async Task Handle_OneEmailFails_OthersAreStillSent()
    {
        // Arrange: two students, the first address fails
        var first = await StudentWithContractAsync("broken@studenthotel.local");
        var second = await StudentWithContractAsync("b@studenthotel.local");
        _ctx.MonthlyCharges.AddRange(Charge(first.Id, 10), Charge(second.Id, 10));
        await _ctx.SaveChangesAsync();
        _email.FailFor = "broken@studenthotel.local";

        // Act
        var result = await Run(Handler());

        // Assert: the failed one is not marked, so the next run tries it again
        Assert.Equal(1, result.EmailsSent);
        Assert.Equal(1, result.EmailsFailed);
        var failedCharge = await _ctx.MonthlyCharges.SingleAsync(x => x.ContractId == first.Id);
        Assert.Null(failedCharge.LastReminderSentAtUtc);
        Assert.Equal(0, failedCharge.RemindersSent);
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        public List<(string To, string Subject, string Body)> Sent { get; } = new();
        public string? FailFor { get; set; }

        public Task SendAsync(string toAddress, string subject, string htmlBody, CancellationToken ct)
        {
            if (toAddress == FailFor)
                throw new InvalidOperationException("SMTP server rejected the address.");

            Sent.Add((toAddress, subject, htmlBody));
            return Task.CompletedTask;
        }
    }
}
