namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.GetById;

/// <summary>
/// One entry, for the edit form.
/// </summary>
public class GetBlacklistEntryByIdQuery : IRequest<GetBlacklistEntryByIdQueryDto>
{
    public int Id { get; set; }
}
