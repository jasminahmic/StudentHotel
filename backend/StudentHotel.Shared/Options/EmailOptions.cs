using System.ComponentModel.DataAnnotations;

namespace StudentHotel.Shared.Options;

/// <summary>
/// Typed e-mail settings from the "Email" section.
/// If PickupDirectory is set, e-mails are saved there as .eml files instead of being
/// sent (used in Development, no mail server needed). Otherwise they go to the SMTP server.
/// </summary>
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required, EmailAddress] public string FromAddress { get; init; } = default!;
    [Required] public string FromName { get; init; } = default!;

    /// <summary>Address of the Angular app, used for links in e-mails (e.g. the activation link).</summary>
    [Required, Url] public string LinkBaseUrl { get; init; } = default!;

    public string? PickupDirectory { get; init; }

    public string? Host { get; init; }
    [Range(1, 65535)] public int Port { get; init; } = 587;
    public bool EnableSsl { get; init; } = true;
    public string? UserName { get; init; }
    public string? Password { get; init; }
}
