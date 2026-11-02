using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Modules.Dashboard.Queries.Reception;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Domain.Entities.Settings;

namespace StudentHotel.Tests.DashboardTests.UnitTests;

/// <summary>
/// Story #14: the reception dashboard counts the same way as the detail pages.
/// Today is 20.10.2026.
/// </summary>
public class ReceptionDashboardUnitTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 10, 20);

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;

    public ReceptionDashboardUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        _ctx = new DatabaseContext(options, _clock);
    }

    public void Dispose() => _ctx.Dispose();

    private Task<GetReceptionDashboardQueryDto> Run() =>
        new GetReceptionDashboardQueryHandler(_ctx, _clock).Handle(new GetReceptionDashboardQuery(), CancellationToken.None);

    private static StudentHotelUserEntity Student(string name) =>
        new() { Firstname = name, Lastname = "Student", Email = $"{name.ToLower()}@studenthotel.local", IsStudent = true, IsEnabled = true };

    private static ContractEntity Contract(StudentHotelUserEntity student, RoomEntity room, DateOnly plannedEnd, ContractStatus status = ContractStatus.Active) =>
        new() { Student = student, Room = room, StartDate = new DateOnly(2026, 10, 1), PlannedEndDate = plannedEnd, Status = status };

    [Fact]
    public async Task EmptyDatabase_AllZero()
    {
        var dto = await Run();

        Assert.Equal(Today, dto.Today);
        Assert.Equal(0, dto.TotalBeds);
        Assert.Equal(0, dto.Residents);
        Assert.Empty(dto.AwayNow);
        Assert.Null(dto.MonthlyPrice);
    }

    [Fact]
    public async Task CountsBedsPeopleChargesAndLists()
    {
        // Arrange: room 101 (2 beds, full), room 102 (3 beds, 1 taken), room 103 inactive (not counted)
        var r101 = new RoomEntity { RoomNumber = "101", Floor = 1, Capacity = 2, IsActive = true };
        var r102 = new RoomEntity { RoomNumber = "102", Floor = 1, Capacity = 3, IsActive = true };
        var r103 = new RoomEntity { RoomNumber = "103", Floor = 1, Capacity = 4, IsActive = false };
        _ctx.Rooms.AddRange(r101, r102, r103);

        var amra = Student("Amra");     // 101, away now, paid
        var emir = Student("Emir");     // 101, leaves in 10 days, unpaid and overdue
        var lejla = Student("Lejla");   // 102, no charge yet this month
        var moved = Student("Moved");   // moved out: no bed, can move in again (old blacklist entry is lifted)
        var waiting = Student("Waiting"); // no contract -> waiting for a room
        var banned = Student("Banned");   // no contract but blacklisted -> not waiting
        _ctx.Users.AddRange(amra, emir, lejla, moved, waiting, banned);

        var cAmra = Contract(amra, r101, new DateOnly(2027, 6, 30));
        var cEmir = Contract(emir, r101, Today.AddDays(10));
        var cLejla = Contract(lejla, r102, new DateOnly(2027, 6, 30));
        var cMoved = Contract(moved, r102, Today.AddDays(5), ContractStatus.Ended);
        _ctx.Contracts.AddRange(cAmra, cEmir, cLejla, cMoved);
        await _ctx.SaveChangesAsync();

        _ctx.AbsenceNotices.AddRange(
            new AbsenceNoticeEntity { ContractId = cAmra.Id, LeaveDate = Today.AddDays(-2), ReturnDate = Today.AddDays(3) },     // away now
            new AbsenceNoticeEntity { ContractId = cEmir.Id, LeaveDate = Today.AddDays(4), ReturnDate = Today.AddDays(6) },      // upcoming
            new AbsenceNoticeEntity { ContractId = cMoved.Id, LeaveDate = Today.AddDays(-1), ReturnDate = Today.AddDays(2) });   // moved out: not away

        _ctx.MonthlyCharges.AddRange(
            new MonthlyChargeEntity { ContractId = cAmra.Id, Year = 2026, Month = 10, Amount = 150m, DueDate = new DateOnly(2026, 10, 10), Status = ChargeStatus.Paid },
            new MonthlyChargeEntity { ContractId = cEmir.Id, Year = 2026, Month = 10, Amount = 150m, DueDate = new DateOnly(2026, 10, 10), Status = ChargeStatus.Unpaid },
            new MonthlyChargeEntity { ContractId = cLejla.Id, Year = 2026, Month = 9, Amount = 140m, DueDate = new DateOnly(2026, 9, 10), Status = ChargeStatus.Unpaid }); // other month

        _ctx.BlacklistEntries.AddRange(
            new BlacklistEntryEntity { Student = banned, Category = BlacklistCategory.Damage, Reason = "Broke the door" },
            new BlacklistEntryEntity { Student = moved, Category = BlacklistCategory.Other, Reason = "Old entry", LiftedAtUtc = DateTime.UtcNow });

        _ctx.AppSettings.Add(new AppSettingsEntity { MonthlyPrice = 150m, DueDay = 10 });
        await _ctx.SaveChangesAsync();

        // Act
        var dto = await Run();

        // Assert: beds (inactive room 103 is not counted)
        Assert.Equal(2, dto.ActiveRooms);
        Assert.Equal(5, dto.TotalBeds);
        Assert.Equal(3, dto.OccupiedBeds);
        Assert.Equal(2, dto.FreeBeds);
        Assert.Equal(1, dto.RoomsWithFreeBed);

        // People
        Assert.Equal(3, dto.Residents);
        Assert.Equal(2, dto.StudentsWithoutRoom); // Waiting + Moved (lifted entry); Banned is blacklisted
        Assert.Equal(1, dto.AwayNowCount);
        Assert.Equal("Amra Student", Assert.Single(dto.AwayNow).StudentName);
        Assert.Equal(1, dto.UpcomingMoveOutsCount);
        Assert.Equal(cEmir.Id, Assert.Single(dto.UpcomingMoveOuts).ContractId);
        Assert.Equal(1, dto.ActiveBlacklistEntries);

        // This month's charges (September's charge is not counted)
        Assert.Equal(1, dto.Charges.PaidCount);
        Assert.Equal(150m, dto.Charges.PaidTotal);
        Assert.Equal(1, dto.Charges.UnpaidCount);
        Assert.Equal(1, dto.Charges.OverdueCount);
        Assert.Equal(1, dto.Charges.ResidentsWithoutCharge); // Lejla

        Assert.Equal(150m, dto.MonthlyPrice);
        Assert.Equal(10, dto.DueDay);
    }
}
