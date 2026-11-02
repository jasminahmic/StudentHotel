namespace StudentHotel.Application.Modules.Accommodation.AbsenceNotices.Queries.List;

/// <summary>
/// Paged list of absence notices for reception and admin. A filter that is null is not applied.
/// </summary>
public sealed class ListAbsenceNoticesQuery : BasePagedQuery<ListAbsenceNoticesQueryDto>
{
    /// <summary>Part of the student's name or e-mail, or of the room number.</summary>
    public string? Search { get; init; }
    public AbsenceStatus? Status { get; init; }
    public int? Floor { get; init; }
}
