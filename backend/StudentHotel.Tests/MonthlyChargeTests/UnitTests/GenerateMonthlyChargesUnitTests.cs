using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Settings;

namespace StudentHotel.Tests.MonthlyChargeTests.UnitTests;

public class GenerateMonthlyChargesUnitTests
{
    private static DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        var fakeClock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider();

        return new DatabaseContext(options, fakeClock);
    }

    private static ContractEntity Contract(int studentId, DateOnly start, DateOnly? end = null) => new()
    {
        StudentId = studentId,
        RoomId = 1,
        StartDate = start,
        PlannedEndDate = new DateOnly(2027, 6, 30),
        Status = end is null ? ContractStatus.Active : ContractStatus.Ended,
        EndDate = end
    };

    [Fact]
    public async Task Handle_ChargesOnlyActiveContracts()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        context.AppSettings.Add(new AppSettingsEntity { MonthlyPrice = 150m, DueDay = 10 });

        var livesHere = Contract(1, new DateOnly(2026, 10, 1));
        var movesInThisMonth = Contract(2, new DateOnly(2026, 11, 20));
        var movedOutThisMonth = Contract(3, new DateOnly(2026, 10, 1), end: new DateOnly(2026, 11, 15));
        var movedOutBefore = Contract(4, new DateOnly(2026, 10, 1), end: new DateOnly(2026, 10, 31));
        var movesInNextMonth = Contract(5, new DateOnly(2026, 12, 1));
        context.Contracts.AddRange(livesHere, movesInThisMonth, movedOutThisMonth, movedOutBefore, movesInNextMonth);
        await context.SaveChangesAsync();

        var handler = new GenerateMonthlyChargesCommandHandler(context);

        // Act
        var result = await handler.Handle(new GenerateMonthlyChargesCommand { Year = 2026, Month = 11 }, CancellationToken.None);

        // Assert: only students who moved in and have not moved out get a bill
        Assert.Equal(2, result.Created);
        Assert.Equal(0, result.Skipped);

        var charges = await context.MonthlyCharges.ToListAsync();
        Assert.Equal(
            new[] { livesHere.Id, movesInThisMonth.Id }.OrderBy(x => x),
            charges.Select(x => x.ContractId).OrderBy(x => x));
        Assert.All(charges, c =>
        {
            Assert.Equal(150m, c.Amount);
            Assert.Equal(new DateOnly(2026, 11, 10), c.DueDate);
            Assert.Equal(ChargeStatus.Unpaid, c.Status);
        });
    }

    [Fact]
    public async Task Handle_PriceChange_KeepsOldAmountOnOldCharges()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var settings = new AppSettingsEntity { MonthlyPrice = 150m, DueDay = 10 };
        context.AppSettings.Add(settings);
        context.Contracts.Add(Contract(1, new DateOnly(2026, 10, 1)));
        await context.SaveChangesAsync();

        var handler = new GenerateMonthlyChargesCommandHandler(context);
        await handler.Handle(new GenerateMonthlyChargesCommand { Year = 2026, Month = 11 }, CancellationToken.None);

        // Act: the price goes up, then December is generated
        settings.MonthlyPrice = 170m;
        await context.SaveChangesAsync();
        await handler.Handle(new GenerateMonthlyChargesCommand { Year = 2026, Month = 12 }, CancellationToken.None);

        // Assert
        var november = await context.MonthlyCharges.SingleAsync(x => x.Month == 11);
        var december = await context.MonthlyCharges.SingleAsync(x => x.Month == 12);
        Assert.Equal(150m, november.Amount);
        Assert.Equal(170m, december.Amount);
        Assert.Equal(new DateOnly(2026, 12, 10), december.DueDate);
    }

    [Fact]
    public async Task Handle_RunTwice_SkipsExistingCharges()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        context.AppSettings.Add(new AppSettingsEntity { MonthlyPrice = 150m, DueDay = 10 });
        context.Contracts.AddRange(Contract(1, new DateOnly(2026, 10, 1)), Contract(2, new DateOnly(2026, 10, 5)));
        await context.SaveChangesAsync();

        var handler = new GenerateMonthlyChargesCommandHandler(context);
        var command = new GenerateMonthlyChargesCommand { Year = 2026, Month = 10 };
        await handler.Handle(command, CancellationToken.None);

        // Act
        var second = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(0, second.Created);
        Assert.Equal(2, second.Skipped);
        Assert.Equal(2, await context.MonthlyCharges.CountAsync());
    }

    [Fact]
    public async Task Handle_WithoutSettings_ThrowsBusinessRule()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var handler = new GenerateMonthlyChargesCommandHandler(context);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            handler.Handle(new GenerateMonthlyChargesCommand { Year = 2026, Month = 10 }, CancellationToken.None));
        Assert.Equal("charges.settings_missing", ex.Code);
    }
}
