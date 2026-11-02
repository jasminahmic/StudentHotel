namespace StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveIn;

public class MoveInCommandHandler(IAppDbContext ctx)
    : IRequestHandler<MoveInCommand, int>
{
    public async Task<int> Handle(MoveInCommand request, CancellationToken ct)
    {
        // 1) The student exists, has the student role and is not blocked
        var student = await ctx.Users
            .AsNoTracking()
            .Where(x => x.Id == request.StudentId)
            .Select(x => new { x.Id, x.IsStudent, x.IsEnabled })
            .FirstOrDefaultAsync(ct);

        if (student is null)
            throw new StudentHotelNotFoundException($"Student (ID={request.StudentId}) not found.");

        if (!student.IsStudent)
            throw new StudentHotelBusinessRuleException("contracts.not_student", "Only a user with the student role can move in.");

        if (!student.IsEnabled)
            throw new StudentHotelBusinessRuleException("contracts.student_disabled", "This student's account is disabled.");

        // A student with an active blacklist entry cannot move in (story #13)
        bool isBlacklisted = await ctx.BlacklistEntries
            .AnyAsync(x => x.StudentId == request.StudentId && x.LiftedAtUtc == null, ct);

        if (isBlacklisted)
            throw new StudentHotelBusinessRuleException("contracts.student_blacklisted", "This student is on the blacklist and cannot move in.");

        // 2) One active contract per student
        bool hasActiveContract = await ctx.Contracts
            .AnyAsync(x => x.StudentId == request.StudentId && x.Status == ContractStatus.Active, ct);

        if (hasActiveContract)
            throw new StudentHotelBusinessRuleException("contracts.student_has_contract", "This student already lives in a room.");

        // 3) The room exists and is in use
        var room = await ctx.Rooms
            .AsNoTracking()
            .Where(x => x.Id == request.RoomId)
            .Select(x => new { x.Id, x.RoomNumber, x.Capacity, x.IsActive })
            .FirstOrDefaultAsync(ct);

        if (room is null)
            throw new StudentHotelNotFoundException($"Room (ID={request.RoomId}) not found.");

        if (!room.IsActive)
            throw new StudentHotelBusinessRuleException("contracts.room_inactive", $"Room {room.RoomNumber} is not in use.");

        // 4) Free bed: every active contract takes one bed
        int occupiedBeds = await ctx.Contracts
            .CountAsync(x => x.RoomId == room.Id && x.Status == ContractStatus.Active, ct);

        if (occupiedBeds >= room.Capacity)
            throw new StudentHotelBusinessRuleException("contracts.room_full", $"Room {room.RoomNumber} has no free bed.");

        var contract = new ContractEntity
        {
            StudentId = student.Id,
            RoomId = room.Id,
            StartDate = request.StartDate,
            PlannedEndDate = request.PlannedEndDate,
            Status = ContractStatus.Active,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
        };

        ctx.Contracts.Add(contract);
        await ctx.SaveChangesAsync(ct);

        return contract.Id;
    }
}
