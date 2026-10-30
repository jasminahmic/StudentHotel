using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Abstractions;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Tests.PaymentTests.UnitTests;

/// <summary>
/// Shared setup for the payment tests: an in-memory database with two students in room 101,
/// each with one unpaid charge for October 2026, plus fakes for the current user and Stripe.
/// </summary>
internal sealed class PaymentTestData : IDisposable
{
    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    public DatabaseContext Context { get; }
    public FakeStripeGateway Stripe { get; } = new();

    public StudentHotelUserEntity Student { get; private set; } = null!;
    public StudentHotelUserEntity OtherStudent { get; private set; } = null!;
    public MonthlyChargeEntity Charge { get; private set; } = null!;
    public MonthlyChargeEntity OtherStudentsCharge { get; private set; } = null!;

    private PaymentTestData()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        Context = new DatabaseContext(options, Clock);
    }

    public static async Task<PaymentTestData> CreateAsync()
    {
        var data = new PaymentTestData();
        var ctx = data.Context;

        data.Student = new StudentHotelUserEntity { Firstname = "Emir", Lastname = "Student", Email = "student@studenthotel.local", IsStudent = true };
        data.OtherStudent = new StudentHotelUserEntity { Firstname = "Test", Lastname = "Student", Email = "test@studenthotel.local", IsStudent = true };
        var room = new RoomEntity { RoomNumber = "101", Floor = 1, Capacity = 2, IsActive = true };
        ctx.Users.AddRange(data.Student, data.OtherStudent);
        ctx.Rooms.Add(room);
        await ctx.SaveChangesAsync();

        var contract = new ContractEntity { StudentId = data.Student.Id, RoomId = room.Id, StartDate = new DateOnly(2026, 10, 1), PlannedEndDate = new DateOnly(2027, 6, 30) };
        var otherContract = new ContractEntity { StudentId = data.OtherStudent.Id, RoomId = room.Id, StartDate = new DateOnly(2026, 10, 1), PlannedEndDate = new DateOnly(2027, 6, 30) };
        ctx.Contracts.AddRange(contract, otherContract);
        await ctx.SaveChangesAsync();

        data.Charge = Unpaid(contract.Id);
        data.OtherStudentsCharge = Unpaid(otherContract.Id);
        ctx.MonthlyCharges.AddRange(data.Charge, data.OtherStudentsCharge);
        await ctx.SaveChangesAsync();

        return data;
    }

    private static MonthlyChargeEntity Unpaid(int contractId) => new()
    {
        ContractId = contractId,
        Year = 2026,
        Month = 10,
        Amount = 150m,
        DueDate = new DateOnly(2026, 10, 10),
        Status = ChargeStatus.Unpaid
    };

    public FakeCurrentUser LoggedInAs(StudentHotelUserEntity user) => new() { UserId = user.Id, IsStudent = user.IsStudent, IsAdmin = user.IsAdmin };

    /// <summary>A paid Stripe session for the given charge.</summary>
    public static StripeSessionInfo PaidSession(int chargeId, decimal amount = 150m, string sessionId = "cs_test_1") =>
        new(sessionId, IsPaid: true, MonthlyChargeId: chargeId, AmountPaid: amount, PaymentIntentId: "pi_test_1");

    public void Dispose() => Context.Dispose();
}

internal sealed class FakeCurrentUser : IAppCurrentUser
{
    public int? UserId { get; init; }
    public string? Email { get; init; }
    public bool IsAuthenticated => UserId is not null;
    public bool IsAdmin { get; init; }
    public bool IsReceptionist { get; init; }
    public bool IsStudent { get; init; }
    public bool IsKitchenStaff { get; init; }
}

/// <summary>Stripe without the network: remembers the last request and returns the session it is given.</summary>
internal sealed class FakeStripeGateway : IStripePaymentGateway
{
    public bool IsConfigured { get; set; } = true;
    public StripeCheckoutRequest? LastRequest { get; private set; }
    public StripeSessionInfo? Session { get; set; }

    public Task<StripeCheckoutSession> CreateCheckoutSessionAsync(StripeCheckoutRequest request, CancellationToken ct)
    {
        LastRequest = request;
        return Task.FromResult(new StripeCheckoutSession("cs_test_1", "https://checkout.stripe.com/c/pay/cs_test_1"));
    }

    public Task<StripeSessionInfo> GetSessionAsync(string sessionId, CancellationToken ct) =>
        Task.FromResult(Session ?? throw new InvalidOperationException("Set Session first."));

    public StripeSessionInfo? ReadPaidSessionFromWebhook(string json, string? signatureHeader) => Session;
}
