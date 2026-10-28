namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.StudentsWithoutRoom;

/// <summary>
/// Students who can move in: student role, account not blocked, no active contract.
/// Used by the student search (autocomplete) on the move-in form.
/// </summary>
public sealed class GetStudentsWithoutRoomQuery : IRequest<List<GetStudentsWithoutRoomQueryDto>>
{
    /// <summary>Part of the first name, last name or e-mail. Empty = first students by name.</summary>
    public string? Search { get; init; }

    /// <summary>The autocomplete shows only a short list.</summary>
    public const int MaxResults = 20;
}
