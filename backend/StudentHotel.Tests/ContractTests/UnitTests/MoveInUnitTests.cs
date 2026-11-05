using FluentValidation.TestHelper;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Identity;

namespace StudentHotel.Tests.ContractTests.UnitTests;

/// <summary>
/// Move-in (story #8): the handler's rules (student, one active contract, room in use, free bed)
/// and the validator's input checks. The blacklist rule is tested in BlacklistUnitTests.
/// </summary>
public class MoveInUnitTests : IDisposable
{
    // "Today" for every test: 20 Oct 2026
    private static readonly DateOnly Today = new(2026, 10, 20);

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly StudentHotelUserEntity _student = new() { Firstname = "Emir", Lastname = "Student", Email = "student@studenthotel.local", IsStudent = true, IsEnabled = true };
    private readonly StudentHotelUserEntity _otherStudent = new() { Firstname = "Test", Lastname = "Student", Email = "test@studenthotel.local", IsStudent = true, IsEnabled = true };
    private readonly StudentHotelUserEntity _receptionist = new() { Firstname = "Amra", Lastname = "Reception", Email = "reception@studenthotel.local", IsReceptionist = true, IsEnabled = true };
    private readonly RoomEntity _room = new() { RoomNumber = "101", Floor = 1, Capacity = 2, IsActive = true };

    public MoveInUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        _ctx = new DatabaseContext(options, _clock);

        _ctx.Users.AddRange(_student, _otherStudent, _receptionist);
        _ctx.Rooms.Add(_room);
        _ctx.SaveChanges();
    }

    public void Dispose() => _ctx.Dispose();

    private MoveInCommand Command(int? studentId = null, int? roomId = null, string? note = null) => new()
    {
        StudentId = studentId ?? _student.Id,
        RoomId = roomId ?? _room.Id,
        StartDate = Today,
        PlannedEndDate = new DateOnly(2027, 6, 30),
        Note = note
    };

    private Task<int> MoveIn(MoveInCommand command) =>
        new MoveInCommandHandler(_ctx).Handle(command, CancellationToken.None);

    private async Task<RoomEntity> AddRoom(string number, int capacity, bool isActive = true)
    {
        var room = new RoomEntity { RoomNumber = number, Floor = 1, Capacity = capacity, IsActive = isActive };
        _ctx.Rooms.Add(room);
        await _ctx.SaveChangesAsync();
        return room;
    }

    private async Task AddContract(StudentHotelUserEntity student, RoomEntity room, ContractStatus status = ContractStatus.Active)
    {
        _ctx.Contracts.Add(new ContractEntity
        {
            StudentId = student.Id,
            RoomId = room.Id,
            StartDate = new DateOnly(2026, 9, 1),
            PlannedEndDate = new DateOnly(2027, 6, 30),
            Status = status,
            EndDate = status == ContractStatus.Ended ? new DateOnly(2026, 10, 1) : null
        });
        await _ctx.SaveChangesAsync();
    }

    // === Handler: happy path ===

    [Fact]
    public async Task Handle_FreeBed_CreatesActiveContractWithTrimmedNote()
    {
        // Act
        int id = await MoveIn(Command(note: "  Key no. 12  "));

        // Assert
        var contract = await _ctx.Contracts.SingleAsync(x => x.Id == id);
        Assert.Equal(_student.Id, contract.StudentId);
        Assert.Equal(_room.Id, contract.RoomId);
        Assert.Equal(Today, contract.StartDate);
        Assert.Equal(new DateOnly(2027, 6, 30), contract.PlannedEndDate);
        Assert.Equal(ContractStatus.Active, contract.Status);
        Assert.Null(contract.EndDate);
        Assert.Equal("Key no. 12", contract.Note);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_EmptyNote_IsSavedAsNull(string? note)
    {
        // Act
        int id = await MoveIn(Command(note: note));

        // Assert
        Assert.Null((await _ctx.Contracts.SingleAsync(x => x.Id == id)).Note);
    }

    [Fact]
    public async Task Handle_LastFreeBed_IsGiven()
    {
        // Arrange: room 101 has 2 beds, one is taken
        await AddContract(_otherStudent, _room);

        // Act
        await MoveIn(Command());

        // Assert
        Assert.Equal(2, await _ctx.Contracts.CountAsync(x => x.RoomId == _room.Id && x.Status == ContractStatus.Active));
    }

    [Fact]
    public async Task Handle_EndedContractsInRoom_DoNotTakeABed()
    {
        // Arrange: a one-bed room whose last resident has moved out
        var single = await AddRoom("102", capacity: 1);
        await AddContract(_otherStudent, single, ContractStatus.Ended);

        // Act
        int id = await MoveIn(Command(roomId: single.Id));

        // Assert
        Assert.True(await _ctx.Contracts.AnyAsync(x => x.Id == id && x.RoomId == single.Id));
    }

    [Fact]
    public async Task Handle_StudentWhoMovedOutBefore_CanMoveInAgain()
    {
        // Arrange: the student only has an ended contract
        await AddContract(_student, _room, ContractStatus.Ended);

        // Act
        await MoveIn(Command());

        // Assert
        Assert.Equal(1, await _ctx.Contracts.CountAsync(x => x.StudentId == _student.Id && x.Status == ContractStatus.Active));
    }

    // === Handler: student rules ===

    [Fact]
    public async Task Handle_UnknownStudent_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() => MoveIn(Command(studentId: 9999)));
        Assert.False(await _ctx.Contracts.AnyAsync());
    }

    [Fact]
    public async Task Handle_NotAStudent_ThrowsNotStudent()
    {
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveIn(Command(studentId: _receptionist.Id)));
        Assert.Equal("contracts.not_student", ex.Code);
    }

    [Fact]
    public async Task Handle_DisabledStudent_ThrowsStudentDisabled()
    {
        // Arrange
        _student.IsEnabled = false;
        await _ctx.SaveChangesAsync();

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveIn(Command()));
        Assert.Equal("contracts.student_disabled", ex.Code);
    }

    [Fact]
    public async Task Handle_StudentAlreadyLivesInARoom_ThrowsHasContract()
    {
        // Arrange: the student lives in another room
        var other = await AddRoom("102", capacity: 2);
        await AddContract(_student, other);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveIn(Command()));
        Assert.Equal("contracts.student_has_contract", ex.Code);
        Assert.Equal(1, await _ctx.Contracts.CountAsync());
    }

    // === Handler: room rules ===

    [Fact]
    public async Task Handle_UnknownRoom_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<StudentHotelNotFoundException>(() => MoveIn(Command(roomId: 9999)));
    }

    [Fact]
    public async Task Handle_RoomNotInUse_ThrowsRoomInactive()
    {
        // Arrange
        var closed = await AddRoom("103", capacity: 2, isActive: false);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveIn(Command(roomId: closed.Id)));
        Assert.Equal("contracts.room_inactive", ex.Code);
    }

    [Fact]
    public async Task Handle_RoomFull_ThrowsRoomFull()
    {
        // Arrange: a one-bed room that is taken
        var single = await AddRoom("102", capacity: 1);
        await AddContract(_otherStudent, single);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveIn(Command(roomId: single.Id)));
        Assert.Equal("contracts.room_full", ex.Code);
        Assert.False(await _ctx.Contracts.AnyAsync(x => x.StudentId == _student.Id));
    }

    // === Validator ===

    private TestValidationResult<MoveInCommand> Validate(MoveInCommand command) =>
        new MoveInCommandValidator(_clock).TestValidate(command);

    private static MoveInCommand ValidCommand() => new()
    {
        StudentId = 1,
        RoomId = 1,
        StartDate = Today,
        PlannedEndDate = new DateOnly(2027, 6, 30)
    };

    [Fact]
    public void Validator_ValidCommand_HasNoErrors()
    {
        Validate(ValidCommand()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validator_NoStudentOrRoom_HasErrors()
    {
        var command = ValidCommand();
        command.StudentId = 0;
        command.RoomId = 0;

        var result = Validate(command);

        result.ShouldHaveValidationErrorFor(x => x.StudentId);
        result.ShouldHaveValidationErrorFor(x => x.RoomId);
    }

    [Theory]
    [InlineData(-30, false)]  // late entry, last allowed day
    [InlineData(-31, true)]   // too far in the past
    [InlineData(180, false)]  // booked ahead, last allowed day
    [InlineData(181, true)]   // too far in the future
    public void Validator_StartDateLimits(int daysFromToday, bool hasError)
    {
        var command = ValidCommand();
        command.StartDate = Today.AddDays(daysFromToday);
        command.PlannedEndDate = command.StartDate.AddMonths(6);

        var result = Validate(command);

        if (hasError)
            result.ShouldHaveValidationErrorFor(x => x.StartDate);
        else
            result.ShouldNotHaveValidationErrorFor(x => x.StartDate);
    }

    [Fact]
    public void Validator_PlannedEndOnStartDay_HasError()
    {
        var command = ValidCommand();
        command.PlannedEndDate = command.StartDate;

        Validate(command).ShouldHaveValidationErrorFor(x => x.PlannedEndDate);
    }

    [Fact]
    public void Validator_ContractLongerThan12Months_HasError()
    {
        var command = ValidCommand();
        command.PlannedEndDate = command.StartDate.AddMonths(12).AddDays(1);

        Validate(command).ShouldHaveValidationErrorFor(x => x.PlannedEndDate);
    }

    [Fact]
    public void Validator_ContractOfExactly12Months_IsAllowed()
    {
        var command = ValidCommand();
        command.PlannedEndDate = command.StartDate.AddMonths(12);

        Validate(command).ShouldNotHaveValidationErrorFor(x => x.PlannedEndDate);
    }

    [Fact]
    public void Validator_NoteTooLong_HasError()
    {
        var command = ValidCommand();
        command.Note = new string('x', ContractEntity.Constraints.NoteMaxLength + 1);

        Validate(command).ShouldHaveValidationErrorFor(x => x.Note);
    }
}
