namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.Candidates;

/// <summary>
/// Students who can be added to the blacklist: student role and no active entry.
/// Used by the student search (autocomplete) on the "add to blacklist" form.
/// </summary>
public sealed class GetBlacklistCandidatesQuery : IRequest<List<GetBlacklistCandidatesQueryDto>>
{
    /// <summary>Part of the first name, last name or e-mail. Empty = first students by name.</summary>
    public string? Search { get; init; }

    /// <summary>The autocomplete shows only a short list.</summary>
    public const int MaxResults = 20;
}
