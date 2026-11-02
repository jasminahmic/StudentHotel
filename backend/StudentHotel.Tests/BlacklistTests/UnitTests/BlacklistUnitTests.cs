using FluentValidation.TestHelper;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Common;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Create;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Delete;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Lift;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Commands.Update;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.Candidates;
using StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.List;
using StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;
using StudentHotel.Application.Modules.Accommodation.Contracts.Queries.StudentsWithoutRoom;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Tests.PaymentTests.UnitTests;

namespace StudentHotel.Tests.BlacklistTests.UnitTests;

public class BlacklistUnitTests : IDisposable
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly StudentHotelUserEntity _student = new() { Firstname = "Emir", Lastname = "Student", Email = "student@studenthotel.local", IsStudent = true, IsEnabled = true };
    private readonly StudentHotelUserEntity _otherStudent = new() { Firstname = "Test", Lastname = "Student", Email = "test@studenthotel.local", IsStudent = true, IsEnabled = true };
    private readonly StudentHotelUserEntity _receptionist = new() { Firstname = "Amra", Lastname = "Reception", Email = "reception@studenthotel.local", IsReceptionist = true, IsEnabled = true };
    private readonly RoomEntity _room = new() { RoomNumber = "101", Floor = 1, Capacity = 2, IsActive = true };

    public BlacklistUnitTests()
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

    private FakeCurrentUser Reception => new() { UserId = _receptionist.Id, IsReceptionist = true };

    private async Task<BlacklistEntryEntity> AddEntry(
        StudentHotelUserEntity student, bool lifted = false, BlacklistCategory category = BlacklistCategory.UnpaidDebt)
    {
        var entry = new BlacklistEntryEntity
        {
            StudentId = student.Id,
            Category = category,
            Reason = "Left owing rent.",
            LiftedAtUtc = lifted ? _clock.GetUtcNow().UtcDateTime : null
        };
        _ctx.BlacklistEntries.Add(entry);
        await _ctx.SaveChangesAsync();
        return entry;
    }

    // === Create ===

    [Fact]
    public async Task Create_Student_SavesTrimmedReasonAndWhoAddedIt()
    {
        // Act
        int id = await new CreateBlacklistEntryCommandHandler(_ctx, Reception).Handle(
            new CreateBlacklistEntryCommand { StudentId = _student.Id, Category = BlacklistCategory.Damage, Reason = "  Broke the window  " },
            CancellationToken.None);

        // Assert
        var entry = await _ctx.BlacklistEntries.SingleAsync(x => x.Id == id);
        Assert.Equal("Broke the window", entry.Reason);
        Assert.Equal(BlacklistCategory.Damage, entry.Category);
        Assert.Equal(_receptionist.Id, entry.AddedByUserId);
        Assert.Null(entry.LiftedAtUtc);
    }

    [Fact]
    public async Task Create_NotAStudent_ThrowsNotStudent()
    {
        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            new CreateBlacklistEntryCommandHandler(_ctx, Reception).Handle(
                new CreateBlacklistEntryCommand { StudentId = _receptionist.Id, Category = BlacklistCategory.Other, Reason = "Some reason" },
                CancellationToken.None));
        Assert.Equal("blacklist.not_student", ex.Code);
    }

    [Fact]
    public async Task Create_StudentAlreadyListed_ThrowsAlreadyListed()
    {
        // Arrange
        await AddEntry(_student);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            new CreateBlacklistEntryCommandHandler(_ctx, Reception).Handle(
                new CreateBlacklistEntryCommand { StudentId = _student.Id, Category = BlacklistCategory.Other, Reason = "Some reason" },
                CancellationToken.None));
        Assert.Equal("blacklist.already_listed", ex.Code);
    }

    [Fact]
    public async Task Create_AfterEarlierEntryWasLifted_IsAllowed()
    {
        // Arrange: an old entry in the history
        await AddEntry(_student, lifted: true);

        // Act
        await new CreateBlacklistEntryCommandHandler(_ctx, Reception).Handle(
            new CreateBlacklistEntryCommand { StudentId = _student.Id, Category = BlacklistCategory.HouseRules, Reason = "Loud again" },
            CancellationToken.None);

        // Assert
        Assert.Equal(2, await _ctx.BlacklistEntries.CountAsync(x => x.StudentId == _student.Id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(" ab ")] // shorter than 5 characters after trimming
    public void CreateValidator_ReasonEmptyOrTooShort_HasError(string reason)
    {
        var result = new CreateBlacklistEntryCommandValidator().TestValidate(
            new CreateBlacklistEntryCommand { StudentId = 1, Category = BlacklistCategory.Other, Reason = reason });

        result.ShouldHaveValidationErrorFor(x => x.Reason);
    }

    [Fact]
    public void CreateValidator_UnknownCategory_HasError()
    {
        var result = new CreateBlacklistEntryCommandValidator().TestValidate(
            new CreateBlacklistEntryCommand { StudentId = 1, Category = (BlacklistCategory)99, Reason = "Some reason" });

        result.ShouldHaveValidationErrorFor(x => x.Category);
    }

    // === Update ===

    [Fact]
    public async Task Update_ActiveEntry_ChangesCategoryAndReason()
    {
        // Arrange
        var entry = await AddEntry(_student);

        // Act
        await new UpdateBlacklistEntryCommandHandler(_ctx).Handle(
            new UpdateBlacklistEntryCommand { Id = entry.Id, Category = BlacklistCategory.Damage, Reason = " Broken door " },
            CancellationToken.None);

        // Assert
        Assert.Equal(BlacklistCategory.Damage, entry.Category);
        Assert.Equal("Broken door", entry.Reason);
    }

    [Fact]
    public async Task Update_LiftedEntry_ThrowsAlreadyLifted()
    {
        // Arrange
        var entry = await AddEntry(_student, lifted: true);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            new UpdateBlacklistEntryCommandHandler(_ctx).Handle(
                new UpdateBlacklistEntryCommand { Id = entry.Id, Category = BlacklistCategory.Damage, Reason = "Broken door" },
                CancellationToken.None));
        Assert.Equal("blacklist.already_lifted", ex.Code);
    }

    // === Lift ===

    [Fact]
    public async Task Lift_ActiveEntry_SetsDateWhoAndNote()
    {
        // Arrange
        var entry = await AddEntry(_student);

        // Act
        await new LiftBlacklistEntryCommandHandler(_ctx, Reception, _clock).Handle(
            new LiftBlacklistEntryCommand { Id = entry.Id, Note = "  Debt paid  " },
            CancellationToken.None);

        // Assert
        Assert.Equal(_clock.GetUtcNow().UtcDateTime, entry.LiftedAtUtc);
        Assert.Equal(_receptionist.Id, entry.LiftedByUserId);
        Assert.Equal("Debt paid", entry.LiftNote);
    }

    [Fact]
    public async Task Lift_AlreadyLifted_ThrowsAlreadyLifted()
    {
        // Arrange
        var entry = await AddEntry(_student, lifted: true);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            new LiftBlacklistEntryCommandHandler(_ctx, Reception, _clock).Handle(
                new LiftBlacklistEntryCommand { Id = entry.Id },
                CancellationToken.None));
        Assert.Equal("blacklist.already_lifted", ex.Code);
    }

    // === Delete ===

    [Fact]
    public async Task Delete_Entry_IsSoftDeletedAndNoLongerListed()
    {
        // Arrange
        var entry = await AddEntry(_student);

        // Act
        await new DeleteBlacklistEntryCommandHandler(_ctx).Handle(
            new DeleteBlacklistEntryCommand { Id = entry.Id }, CancellationToken.None);

        // Assert
        Assert.False(await _ctx.BlacklistEntries.AnyAsync());
        Assert.True((await _ctx.BlacklistEntries.IgnoreQueryFilters().SingleAsync()).IsDeleted);
    }

    // === Move-in block ===

    private Task<int> MoveIn(StudentHotelUserEntity student) =>
        new MoveInCommandHandler(_ctx).Handle(
            new MoveInCommand { StudentId = student.Id, RoomId = _room.Id, StartDate = new DateOnly(2026, 10, 20), PlannedEndDate = new DateOnly(2027, 6, 30) },
            CancellationToken.None);

    [Fact]
    public async Task MoveIn_BlacklistedStudent_ThrowsStudentBlacklisted()
    {
        // Arrange
        await AddEntry(_student);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() => MoveIn(_student));
        Assert.Equal("contracts.student_blacklisted", ex.Code);
        Assert.False(await _ctx.Contracts.AnyAsync());
    }

    [Fact]
    public async Task MoveIn_AfterEntryWasLifted_CreatesContract()
    {
        // Arrange
        await AddEntry(_student, lifted: true);

        // Act
        int id = await MoveIn(_student);

        // Assert
        Assert.True(await _ctx.Contracts.AnyAsync(x => x.Id == id && x.StudentId == _student.Id));
    }

    [Fact]
    public async Task StudentsWithoutRoom_LeavesOutBlacklistedStudents()
    {
        // Arrange
        await AddEntry(_student);

        // Act
        var students = await new GetStudentsWithoutRoomQueryHandler(_ctx).Handle(
            new GetStudentsWithoutRoomQuery(), CancellationToken.None);

        // Assert
        Assert.Equal([_otherStudent.Id], students.Select(x => x.Id));
    }

    [Fact]
    public async Task Candidates_LeavesOutListedStudentsAndStaff()
    {
        // Arrange: _student is listed, the receptionist is not a student
        await AddEntry(_student);

        // Act
        var candidates = await new GetBlacklistCandidatesQueryHandler(_ctx).Handle(
            new GetBlacklistCandidatesQuery(), CancellationToken.None);

        // Assert
        Assert.Equal([_otherStudent.Id], candidates.Select(x => x.Id));
    }

    // === List ===

    private Task<PageResult<ListBlacklistEntriesQueryDto>> List(ListBlacklistEntriesQuery query) =>
        new ListBlacklistEntriesQueryHandler(_ctx).Handle(query, CancellationToken.None);

    [Fact]
    public async Task List_IsActiveFilter_ReturnsOnlyActiveOrOnlyLifted()
    {
        // Arrange
        var active = await AddEntry(_student);
        var lifted = await AddEntry(_otherStudent, lifted: true);

        // Act
        var activeOnly = await List(new ListBlacklistEntriesQuery { IsActive = true });
        var liftedOnly = await List(new ListBlacklistEntriesQuery { IsActive = false });

        // Assert
        Assert.Equal([active.Id], activeOnly.Items.Select(x => x.Id));
        Assert.True(activeOnly.Items[0].IsActive);
        Assert.Equal([lifted.Id], liftedOnly.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task List_CategoryAndSearchFilters_AreApplied()
    {
        // Arrange
        await AddEntry(_student, category: BlacklistCategory.Damage);
        var other = await AddEntry(_otherStudent, category: BlacklistCategory.UnpaidDebt);

        // Act
        var byCategory = await List(new ListBlacklistEntriesQuery { Category = BlacklistCategory.UnpaidDebt });
        var bySearch = await List(new ListBlacklistEntriesQuery { Search = "TEST@" });

        // Assert
        Assert.Equal([other.Id], byCategory.Items.Select(x => x.Id));
        Assert.Equal([other.Id], bySearch.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task List_AddedDateRange_IncludesWholeLastDay()
    {
        // Arrange: one entry on 21 Oct, one on 30 Oct late in the evening
        // (the fake clock starts on 20 Oct and can only move forward)
        _clock.SetUtcNow(new DateTimeOffset(2026, 10, 21, 9, 0, 0, TimeSpan.Zero));
        var early = await AddEntry(_student);
        _clock.SetUtcNow(new DateTimeOffset(2026, 10, 30, 23, 30, 0, TimeSpan.Zero));
        var late = await AddEntry(_otherStudent);

        // Act
        var result = await List(new ListBlacklistEntriesQuery { AddedFrom = new DateOnly(2026, 10, 22), AddedTo = new DateOnly(2026, 10, 30) });

        // Assert
        Assert.Equal([late.Id], result.Items.Select(x => x.Id));
        Assert.DoesNotContain(early.Id, result.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task List_StudentLivingInRoom_ShowsCurrentRoom()
    {
        // Arrange: blacklisted while living in room 101
        _ctx.Contracts.Add(new ContractEntity { StudentId = _student.Id, RoomId = _room.Id, StartDate = new DateOnly(2026, 10, 1), PlannedEndDate = new DateOnly(2027, 6, 30) });
        await _ctx.SaveChangesAsync();
        await AddEntry(_student);

        // Act
        var result = await List(new ListBlacklistEntriesQuery());

        // Assert
        Assert.Equal("101", result.Items.Single().CurrentRoomNumber);
    }

    [Fact]
    public void ListValidator_ToBeforeFrom_HasError()
    {
        var result = new ListBlacklistEntriesQueryValidator().TestValidate(
            new ListBlacklistEntriesQuery { AddedFrom = new DateOnly(2026, 10, 10), AddedTo = new DateOnly(2026, 10, 9) });

        result.ShouldHaveValidationErrorFor(x => x.AddedTo);
    }
}
