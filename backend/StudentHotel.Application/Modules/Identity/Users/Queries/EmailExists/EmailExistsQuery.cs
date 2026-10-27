namespace StudentHotel.Application.Modules.Identity.Users.Queries.EmailExists;

/// <summary>
/// Used by the async validator on the user form: "e-mail already used".
/// </summary>
public sealed class EmailExistsQuery : IRequest<bool>
{
    public required string Email { get; init; }

    /// <summary>In edit mode: the user being edited, so their own e-mail is not reported as taken.</summary>
    public int? ExcludeId { get; init; }
}
