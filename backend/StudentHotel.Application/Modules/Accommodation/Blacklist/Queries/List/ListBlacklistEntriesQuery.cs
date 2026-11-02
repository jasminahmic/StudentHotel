namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.List;

/// <summary>
/// Paged blacklist for reception and admin with 5 optional filters.
/// A filter that is null is not applied.
/// </summary>
public sealed class ListBlacklistEntriesQuery : BasePagedQuery<ListBlacklistEntriesQueryDto>
{
    /// <summary>Part of the student's first name, last name or e-mail.</summary>
    public string? Search { get; init; }
    public BlacklistCategory? Category { get; init; }

    /// <summary>true = only active entries (they block move-in), false = only lifted ones.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Added on or after this day.</summary>
    public DateOnly? AddedFrom { get; init; }

    /// <summary>Added on or before this day.</summary>
    public DateOnly? AddedTo { get; init; }
}
