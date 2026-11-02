namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.Create;

public class CreateAbsenceNoticeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateAbsenceNoticeCommand, int>
{
    public async Task<int> Handle(CreateAbsenceNoticeCommand request, CancellationToken ct)
    {
        var contract = await ctx.Contracts
            .AsNoTracking()
            .Where(x => x.StudentId == currentUser.UserId && x.Status == ContractStatus.Active)
            .FirstOrDefaultAsync(ct);

        // Only a student who lives in the hotel can be away from it
        if (contract is null)
            throw new StudentHotelBusinessRuleException("absences.no_contract", "You do not have an active contract.");

        // A move-in can be booked ahead, so the contract may not have started yet
        if (request.LeaveDate < contract.StartDate)
            throw new StudentHotelBusinessRuleException(
                "absences.before_move_in",
                $"Leave date cannot be before the move-in date ({contract.StartDate:dd.MM.yyyy}).");

        // Two periods overlap when each one starts before the other one ends.
        // Returning on the day the next absence starts is fine: ReturnDate is not an absent day.
        bool overlaps = await ctx.AbsenceNotices.AnyAsync(
            x => x.ContractId == contract.Id
              && x.LeaveDate < request.ReturnDate
              && request.LeaveDate < x.ReturnDate,
            ct);

        if (overlaps)
            throw new StudentHotelBusinessRuleException("absences.overlap", "You already have an absence notice for these dates.");

        var notice = new AbsenceNoticeEntity
        {
            ContractId = contract.Id,
            LeaveDate = request.LeaveDate,
            ReturnDate = request.ReturnDate,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
        };

        ctx.AbsenceNotices.Add(notice);
        await ctx.SaveChangesAsync(ct);

        return notice.Id;
    }
}
