using FluentValidation.TestHelper;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;
using StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveOut;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Domain.Entities.Settings;

namespace StudentHotel.Tests.ContractTests.UnitTests;

/// <summary>
/// Move-out (story #9): ending the contract frees the bed and stops new monthly charges.
/// </summary>
public class MoveOutUnitTests : IDisposable
{
    // "Today" for every test: 20 Oct 2026
    private static readonly DateOnly Today = new(2026, 10, 20);
    private static readonly DateOnly MovedIn = new(2026, 10, 1);

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly StudentHotelUserEntity _student = new() { Firstname = "Emir", Lastname = "Student", Email = "student@studenthotel.local", IsStudent = true, IsEnabled = true };
    private readonly StudentHotelUserEntity _newStudent = new() { Firstname = "Test", Lastname = "Student", Email = "test@studenthotel.local", IsStudent = true, IsEnabled = true };
    private readonly RoomEntity _singleRoom = new() { RoomNumber = "101", Floor = 1, Capacity = 1, IsActive = true };
    private readonly ContractEntity _contract;

    public MoveOutUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        _ctx = new DatabaseContext(options, _clock);

        _ctx.Users.AddRange(_student, _newStudent);
        _ctx.Rooms.Add(_singleRoom);
        _ctx.SaveChanges();

        // _student lives in the one-bed room 101, so the room is full
        _contract = new ContractEntity { StudentId = _student.Id, RoomId = _singleRoom.Id, StartDate = MovedIn, PlannedEndDate = new DateOnly(2027, 6, 30) };
        _ctx.Contracts.Add(_contract);
        _ctx.SaveChanges();
    }

    public void Dispose() => _ctx.Dispose();

    private Task MoveOut(DateOnly endDate, string? note = null, int? contractId = null) =>
        new MoveOutCommandHandler(_ctx).Handle(
            new MoveOutCommand { ContractId = contractId ?? _contract.Id, EndDate = endDate, Note = note },
            CancellationToken.None);

    // === Handler ===

    [Fact]
    public async Task Handle_ActiveContract_EndsItWithDateAndTrimmedNote()
    {
        // Act
        await MoveOut(Today, "  Keys returned  ");

        // Assert
        Assert.Equal(ContractStatus.Ended, _contract.Status);
        Assert.Equal(Today, _contract.EndDate);
        Assert.Equal("Keys returned", _contract.EndNote);
    }

    [Fact]
    public async Task Handle_EmptyNote_IsSavedAsNull()
    {
        await MoveOut(Today, "   ");

        Assert.Null(_contract.EndNote);
    }

    [Fact]
    public async Task Handle_SameDayAsMoveIn_IsAllowed()
    {
        // A move-in entered by mistake can be ended on the same day
        await MoveOut(MovedIn);

        Assert.Equal(ContractStatus.Ended, _contract.Status);
    }

    [Fact]
    public async Task Handle_BeforeMoveInDate_ThrowsEndBeforeStartAndChangesNothing()
    {
        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveOut(MovedIn.AddDays(-1)));
        Assert.Equal("contracts.end_before_start", ex.Code);
        Assert.Equal(ContractStatus.Active, _contract.Status);
        Assert.Null(_contract.EndDate);
    }

    [Fact]
    public async Task Handle_AlreadyEnded_ThrowsAlreadyEnded()
    {
        // Arrange: someone else moved the student out a moment ago
        await MoveOut(Today);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveOut(Today));
        Assert.Equal("contracts.already_ended", ex.Code);
    }

    [Fact]
    public async Task Handle_UnknownContract_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() => MoveOut(Today, contractId: 9999));
    }

    // === What a move-out changes elsewhere ===

    [Fact]
    public async Task Handle_FreesTheBed_SoAnotherStudentCanMoveIn()
    {
        // Arrange: the room is full before the move-out
        var moveIn = new MoveInCommand { StudentId = _newStudent.Id, RoomId = _singleRoom.Id, StartDate = Today, PlannedEndDate = new DateOnly(2027, 6, 30) };
        var full = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            new MoveInCommandHandler(_ctx).Handle(moveIn, CancellationToken.None));
        Assert.Equal("contracts.room_full", full.Code);

        // Act
        await MoveOut(Today);
        int newId = await new MoveInCommandHandler(_ctx).Handle(moveIn, CancellationToken.None);

        // Assert: one active contract in the room, and it is the new student's
        var active = await _ctx.Contracts.Where(x => x.RoomId == _singleRoom.Id && x.Status == ContractStatus.Active).ToListAsync();
        Assert.Equal(newId, Assert.Single(active).Id);
    }

    [Fact]
    public async Task Handle_StopsNewMonthlyCharges()
    {
        // Arrange
        _ctx.AppSettings.Add(new AppSettingsEntity { MonthlyPrice = 150m, DueDay = 10 });
        await _ctx.SaveChangesAsync();

        // Act: move out in October, then generate November's charges
        await MoveOut(Today);
        var result = await new GenerateMonthlyChargesCommandHandler(_ctx).Handle(
            new GenerateMonthlyChargesCommand { Year = 2026, Month = 11 }, CancellationToken.None);

        // Assert
        Assert.Equal(0, result.Created);
        Assert.False(await _ctx.MonthlyCharges.AnyAsync(x => x.ContractId == _contract.Id));
    }

    // === Validator ===

    private TestValidationResult<MoveOutCommand> Validate(MoveOutCommand command) =>
        new MoveOutCommandValidator(_clock).TestValidate(command);

    [Fact]
    public void Validator_ValidCommand_HasNoErrors()
    {
        Validate(new MoveOutCommand { ContractId = 1, EndDate = Today, Note = "Keys returned" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validator_NoContract_HasError()
    {
        Validate(new MoveOutCommand { ContractId = 0, EndDate = Today })
            .ShouldHaveValidationErrorFor(x => x.ContractId);
    }

    [Theory]
    [InlineData(0, false)]    // today
    [InlineData(1, true)]     // tomorrow: the bed is freed right away, so no future dates
    [InlineData(-30, false)]  // late entry, last allowed day
    [InlineData(-31, true)]   // too far in the past
    public void Validator_EndDateLimits(int daysFromToday, bool hasError)
    {
        var result = Validate(new MoveOutCommand { ContractId = 1, EndDate = Today.AddDays(daysFromToday) });

        if (hasError)
            result.ShouldHaveValidationErrorFor(x => x.EndDate);
        else
            result.ShouldNotHaveValidationErrorFor(x => x.EndDate);
    }

    [Fact]
    public void Validator_NoteTooLong_HasError()
    {
        Validate(new MoveOutCommand { ContractId = 1, EndDate = Today, Note = new string('x', ContractEntity.Constraints.NoteMaxLength + 1) })
            .ShouldHaveValidationErrorFor(x => x.Note);
    }
}
