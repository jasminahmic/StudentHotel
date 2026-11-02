namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Commands.End;

public class EndAbsenceNoticeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<EndAbsenceNoticeCommand, Unit>
{
    public async Task<Unit> Handle(EndAbsenceNoticeCommand request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        // Someone else's notice looks the same as a missing one
        var notice = await ctx.AbsenceNotices
            .Include(x => x.Contract)
            .Where(x => x.Id == request.Id && x.Contract.StudentId == currentUser.UserId)
            .FirstOrDefaultAsync(ct);

        if (notice is null)
            throw new StudentHotelNotFoundException($"Absence notice (ID={request.Id}) not found.");

        if (notice.ReturnDate <= today || notice.Contract.Status != ContractStatus.Active)
            throw new StudentHotelBusinessRuleException("absences.already_finished", "This absence is already finished.");

        // Not gone for a full day (not left yet, or back on the same day): nothing to keep.
        // Otherwise the absence really happened, so it stays in the history and ends today.
        if (notice.LeaveDate >= today)
            ctx.AbsenceNotices.Remove(notice); // soft delete
        else
            notice.ReturnDate = today;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
