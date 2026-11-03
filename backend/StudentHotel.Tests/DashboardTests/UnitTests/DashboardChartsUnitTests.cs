using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Modules.Dashboard.Queries.Charts;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Tests.DashboardTests.UnitTests;

/// <summary>
/// Story #16: numbers for the dashboard charts. Today is 20.10.2026.
/// </summary>
public class DashboardChartsUnitTests : IDisposable
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;

    public DashboardChartsUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        _ctx = new DatabaseContext(options, _clock);
    }

    public void Dispose() => _ctx.Dispose();

    private Task<GetDashboardChartsQueryDto> Run(int months) =>
        new GetDashboardChartsQueryHandler(_ctx, _clock).Handle(new GetDashboardChartsQuery { Months = months }, CancellationToken.None);

    private static StudentHotelUserEntity Student(string name) =>
        new() { Firstname = name, Lastname = "Student", Email = $"{name.ToLower()}@studenthotel.local", IsStudent = true, IsEnabled = true };

    private static MonthlyChargeEntity Charge(ContractEntity contract, int month, decimal amount, ChargeStatus status) =>
        new() { Contract = contract, Year = 2026, Month = month, Amount = amount, DueDate = new DateOnly(2026, month, 10), Status = status };

    private static PaymentEntity Payment(MonthlyChargeEntity charge, PaymentMethod method, DateTime paidAtUtc) =>
        new() { MonthlyCharge = charge, Amount = charge.Amount, Method = method, PaidAtUtc = paidAtUtc };

    [Fact]
    public async Task EmptyDatabase_OneZeroRowPerMonth_EndingWithThisMonth()
    {
        var dto = await Run(6);

        Assert.Equal(6, dto.Months.Count);
        Assert.Equal((2026, 5), (dto.Months[0].Year, dto.Months[0].Month));
        Assert.Equal((2026, 10), (dto.Months[^1].Year, dto.Months[^1].Month));
        Assert.All(dto.Months, m =>
        {
            Assert.Equal(0m, m.PaidAmount);
            Assert.Equal(0m, m.UnpaidAmount);
            Assert.Equal(0, m.Residents);
        });
        Assert.Equal(0, dto.TotalBedsNow);
        Assert.Equal(0, dto.PaymentMethods.StripeCount);
        Assert.Empty(dto.Floors);
    }

    [Fact]
    public async Task SumsChargesPaymentsResidentsAndFloors()
    {
        // Arrange: floor 1 = room 101 (2 beds), floor 2 = room 201 (3 beds), floor 3 = inactive room (not counted)
        var r101 = new RoomEntity { RoomNumber = "101", Floor = 1, Capacity = 2, IsActive = true };
        var r201 = new RoomEntity { RoomNumber = "201", Floor = 2, Capacity = 3, IsActive = true };
        var r301 = new RoomEntity { RoomNumber = "301", Floor = 3, Capacity = 4, IsActive = false };
        _ctx.Rooms.AddRange(r101, r201, r301);

        // A lives here the whole time; B moved in on 5.10.; C moved out on 30.9.;
        // D has booked a bed from 1.11. (takes a bed, but does not live here yet); E left in May
        var a = new ContractEntity { Student = Student("A"), Room = r101, StartDate = new(2026, 7, 1), PlannedEndDate = new(2027, 6, 30) };
        var b = new ContractEntity { Student = Student("B"), Room = r101, StartDate = new(2026, 10, 5), PlannedEndDate = new(2027, 6, 30) };
        var c = new ContractEntity { Student = Student("C"), Room = r201, StartDate = new(2026, 6, 1), PlannedEndDate = new(2027, 6, 30), Status = ContractStatus.Ended, EndDate = new(2026, 9, 30) };
        var d = new ContractEntity { Student = Student("D"), Room = r201, StartDate = new(2026, 11, 1), PlannedEndDate = new(2027, 6, 30) };
        var e = new ContractEntity { Student = Student("E"), Room = r201, StartDate = new(2026, 1, 1), PlannedEndDate = new(2026, 6, 30), Status = ContractStatus.Ended, EndDate = new(2026, 5, 31) };
        _ctx.Contracts.AddRange(a, b, c, d, e);

        var aJul = Charge(a, 7, 150m, ChargeStatus.Paid); // before the period: not counted
        var aAug = Charge(a, 8, 150m, ChargeStatus.Paid);
        var aSep = Charge(a, 9, 150m, ChargeStatus.Paid);
        var aOct = Charge(a, 10, 150m, ChargeStatus.Unpaid);
        var bOct = Charge(b, 10, 150m, ChargeStatus.Paid);
        var cAug = Charge(c, 8, 140m, ChargeStatus.Paid);
        var cSep = Charge(c, 9, 140m, ChargeStatus.Unpaid);
        _ctx.MonthlyCharges.AddRange(aJul, aAug, aSep, aOct, bOct, cAug, cSep);

        _ctx.Payments.AddRange(
            Payment(aJul, PaymentMethod.Stripe, new DateTime(2026, 7, 5, 0, 0, 0, DateTimeKind.Utc)), // before the period
            Payment(aAug, PaymentMethod.Stripe, new DateTime(2026, 8, 5, 0, 0, 0, DateTimeKind.Utc)),
            Payment(cAug, PaymentMethod.Cash, new DateTime(2026, 8, 7, 0, 0, 0, DateTimeKind.Utc)),
            Payment(aSep, PaymentMethod.Stripe, new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc)),
            Payment(bOct, PaymentMethod.Stripe, new DateTime(2026, 10, 6, 0, 0, 0, DateTimeKind.Utc)));
        await _ctx.SaveChangesAsync();

        // Act: August, September, October
        var dto = await Run(3);

        // Assert: charges per month
        Assert.Equal(3, dto.Months.Count);
        var (aug, sep, oct) = (dto.Months[0], dto.Months[1], dto.Months[2]);
        Assert.Equal(8, aug.Month);
        Assert.Equal((290m, 0m), (aug.PaidAmount, aug.UnpaidAmount));
        Assert.Equal((150m, 140m), (sep.PaidAmount, sep.UnpaidAmount));
        Assert.Equal((150m, 150m), (oct.PaidAmount, oct.UnpaidAmount));

        // Residents: 31.8. = A + C; 30.9. = A (C moved out that day); today = A + B (D starts in November)
        Assert.Equal(2, aug.Residents);
        Assert.Equal(1, sep.Residents);
        Assert.Equal(2, oct.Residents);

        // Payments since 1.8. (July's is not counted)
        Assert.Equal(3, dto.PaymentMethods.StripeCount);
        Assert.Equal(450m, dto.PaymentMethods.StripeAmount);
        Assert.Equal(1, dto.PaymentMethods.CashCount);
        Assert.Equal(140m, dto.PaymentMethods.CashAmount);

        // Beds per floor today (D's booking takes a bed; the inactive floor 3 is not shown)
        Assert.Equal(5, dto.TotalBedsNow);
        Assert.Collection(dto.Floors,
            f => Assert.Equal((1, 2, 2), (f.Floor, f.TotalBeds, f.OccupiedBeds)),
            f => Assert.Equal((2, 3, 1), (f.Floor, f.TotalBeds, f.OccupiedBeds)));
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(12, true)]
    [InlineData(13, false)]
    public void Validator_MonthsMustBeBetween3And12(int months, bool isValid)
    {
        var result = new GetDashboardChartsQueryValidator().Validate(new GetDashboardChartsQuery { Months = months });

        Assert.Equal(isValid, result.IsValid);
    }
}
