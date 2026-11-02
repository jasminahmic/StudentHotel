using FluentValidation.TestHelper;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.Create;
using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.End;
using StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.List;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Tests.PaymentTests.UnitTests;

namespace StudentHotel.Tests.AbsenceNoticeTests.UnitTests;

public class AbsenceNoticeUnitTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 10, 20);

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly StudentHotelUserEntity _student = new() { Firstname = "Emir", Lastname = "Student", Email = "student@studenthotel.local", IsStudent = true };
    private readonly StudentHotelUserEntity _otherStudent = new() { Firstname = "Test", Lastname = "Student", Email = "test@studenthotel.local", IsStudent = true };
    private ContractEntity _contract = null!;

    public AbsenceNoticeUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        _ctx = new DatabaseContext(options, _clock);

        var room = new RoomEntity { RoomNumber = "101", Floor = 1, Capacity = 2, IsActive = true };
        _ctx.Users.AddRange(_student, _otherStudent);
        _ctx.Rooms.Add(room);
        _ctx.SaveChanges();

        _contract = new ContractEntity { StudentId = _student.Id, RoomId = room.Id, StartDate = new DateOnly(2026, 10, 1), PlannedEndDate = new DateOnly(2027, 6, 30) };
        _ctx.Contracts.Add(_contract);
        _ctx.SaveChanges();
    }

    public void Dispose() => _ctx.Dispose();

    private CreateAbsenceNoticeCommandHandler CreateHandler(StudentHotelUserEntity? user = null) =>
        new(_ctx, new FakeCurrentUser { UserId = (user ?? _student).Id, IsStudent = true });

    private EndAbsenceNoticeCommandHandler EndHandler(StudentHotelUserEntity? user = null) =>
        new(_ctx, new FakeCurrentUser { UserId = (user ?? _student).Id, IsStudent = true }, _clock);

    private async Task<AbsenceNoticeEntity> AddNotice(int leaveInDays, int returnInDays)
    {
        var notice = new AbsenceNoticeEntity { ContractId = _contract.Id, LeaveDate = Today.AddDays(leaveInDays), ReturnDate = Today.AddDays(returnInDays) };
        _ctx.AbsenceNotices.Add(notice);
        await _ctx.SaveChangesAsync();
        return notice;
    }

    // === Create ===

    [Fact]
    public async Task Create_ValidDates_SavesNoticeOnStudentsContract()
    {
        // Act
        int id = await CreateHandler().Handle(
            new CreateAbsenceNoticeCommand { LeaveDate = Today.AddDays(2), ReturnDate = Today.AddDays(4), Note = "  Going home  " },
            CancellationToken.None);

        // Assert
        var notice = await _ctx.AbsenceNotices.SingleAsync(x => x.Id == id);
        Assert.Equal(_contract.Id, notice.ContractId);
        Assert.Equal("Going home", notice.Note);
    }

    [Fact]
    public async Task Create_StudentWithoutContract_ThrowsNoContract()
    {
        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            CreateHandler(_otherStudent).Handle(
                new CreateAbsenceNoticeCommand { LeaveDate = Today.AddDays(1), ReturnDate = Today.AddDays(2) },
                CancellationToken.None));
        Assert.Equal("absences.no_contract", ex.Code);
    }

    [Fact]
    public async Task Create_BeforeMoveIn_ThrowsBeforeMoveIn()
    {
        // Arrange: the move-in is booked ahead
        _contract.StartDate = Today.AddDays(10);
        await _ctx.SaveChangesAsync();

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            CreateHandler().Handle(
                new CreateAbsenceNoticeCommand { LeaveDate = Today.AddDays(1), ReturnDate = Today.AddDays(2) },
                CancellationToken.None));
        Assert.Equal("absences.before_move_in", ex.Code);
    }

    [Theory]
    [InlineData(4, 6)]  // starts inside the existing absence
    [InlineData(1, 3)]  // ends inside it
    [InlineData(1, 8)]  // covers it
    public async Task Create_OverlappingDates_ThrowsOverlap(int leaveInDays, int returnInDays)
    {
        // Arrange: away on days 2, 3 and 4; back on day 5
        await AddNotice(2, 5);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            CreateHandler().Handle(
                new CreateAbsenceNoticeCommand { LeaveDate = Today.AddDays(leaveInDays), ReturnDate = Today.AddDays(returnInDays) },
                CancellationToken.None));
        Assert.Equal("absences.overlap", ex.Code);
    }

    [Fact]
    public async Task Create_LeavingOnTheDayOfReturn_IsAllowed()
    {
        // Arrange
        await AddNotice(2, 5);

        // Act
        await CreateHandler().Handle(
            new CreateAbsenceNoticeCommand { LeaveDate = Today.AddDays(5), ReturnDate = Today.AddDays(7) },
            CancellationToken.None);

        // Assert
        Assert.Equal(2, await _ctx.AbsenceNotices.CountAsync());
    }

    // === Validator ===

    [Fact]
    public void Validator_PastLeaveDate_HasError()
    {
        var result = new CreateAbsenceNoticeCommandValidator(_clock).TestValidate(
            new CreateAbsenceNoticeCommand { LeaveDate = Today.AddDays(-1), ReturnDate = Today.AddDays(1) });

        result.ShouldHaveValidationErrorFor(x => x.LeaveDate);
    }

    [Theory]
    [InlineData(0)]   // same day
    [InlineData(-1)]  // before leaving
    [InlineData(91)]  // too long
    public void Validator_WrongReturnDate_HasError(int daysAfterLeaving)
    {
        var result = new CreateAbsenceNoticeCommandValidator(_clock).TestValidate(
            new CreateAbsenceNoticeCommand { LeaveDate = Today, ReturnDate = Today.AddDays(daysAfterLeaving) });

        result.ShouldHaveValidationErrorFor(x => x.ReturnDate);
    }

    [Fact]
    public void Validator_ValidDates_HasNoErrors()
    {
        var result = new CreateAbsenceNoticeCommandValidator(_clock).TestValidate(
            new CreateAbsenceNoticeCommand { LeaveDate = Today, ReturnDate = Today.AddDays(90) });

        result.ShouldNotHaveAnyValidationErrors();
    }

    // === End ===

    [Fact]
    public async Task End_WhileAway_MovesReturnDateToToday()
    {
        // Arrange
        var notice = await AddNotice(-3, 4);

        // Act
        await EndHandler().Handle(new EndAbsenceNoticeCommand { Id = notice.Id }, CancellationToken.None);

        // Assert
        var saved = await _ctx.AbsenceNotices.SingleAsync();
        Assert.Equal(Today, saved.ReturnDate);
    }

    [Theory]
    [InlineData(2, 4)]  // has not left yet
    [InlineData(0, 4)]  // leaves today, so never really gone
    public async Task End_BeforeAFullDayAway_RemovesNotice(int leaveInDays, int returnInDays)
    {
        // Arrange
        var notice = await AddNotice(leaveInDays, returnInDays);

        // Act
        await EndHandler().Handle(new EndAbsenceNoticeCommand { Id = notice.Id }, CancellationToken.None);

        // Assert
        Assert.False(await _ctx.AbsenceNotices.AnyAsync());
    }

    [Fact]
    public async Task End_FinishedNotice_ThrowsAlreadyFinished()
    {
        // Arrange
        var notice = await AddNotice(-5, -2);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            EndHandler().Handle(new EndAbsenceNoticeCommand { Id = notice.Id }, CancellationToken.None));
        Assert.Equal("absences.already_finished", ex.Code);
    }

    [Fact]
    public async Task End_OtherStudentsNotice_ThrowsNotFound()
    {
        // Arrange
        var notice = await AddNotice(1, 3);

        // Act + Assert
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() =>
            EndHandler(_otherStudent).Handle(new EndAbsenceNoticeCommand { Id = notice.Id }, CancellationToken.None));
    }

    // === Who is away ===

    [Fact]
    public async Task List_AwayFilter_ShowsOnlyStudentsAwayToday()
    {
        // Arrange
        var away = await AddNotice(-1, 2);
        await AddNotice(3, 5);    // upcoming
        await AddNotice(-5, -2);  // finished
        await AddNotice(-2, 0);   // back today, so no longer away
        var handler = new ListAbsenceNoticesQueryHandler(_ctx, _clock);

        // Act
        var result = await handler.Handle(new ListAbsenceNoticesQuery { Status = AbsenceStatus.Away }, CancellationToken.None);

        // Assert
        var item = Assert.Single(result.Items);
        Assert.Equal(away.Id, item.Id);
        Assert.Equal(AbsenceStatus.Away, item.Status);
    }

    [Fact]
    public async Task List_StudentMovedOut_IsNoLongerAway()
    {
        // Arrange
        await AddNotice(-1, 2);
        _contract.Status = ContractStatus.Ended;
        await _ctx.SaveChangesAsync();
        var handler = new ListAbsenceNoticesQueryHandler(_ctx, _clock);

        // Act
        var away = await handler.Handle(new ListAbsenceNoticesQuery { Status = AbsenceStatus.Away }, CancellationToken.None);
        var finished = await handler.Handle(new ListAbsenceNoticesQuery { Status = AbsenceStatus.Finished }, CancellationToken.None);

        // Assert
        Assert.Empty(away.Items);
        Assert.Equal(AbsenceStatus.Finished, Assert.Single(finished.Items).Status);
    }
}
