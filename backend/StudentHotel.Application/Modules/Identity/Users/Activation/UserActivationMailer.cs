using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using StudentHotel.Shared.Options;

namespace StudentHotel.Application.Modules.Identity.Users.Activation;

/// <summary>
/// Activation e-mail with a one-time token.
/// The raw token is only in the e-mail link; the database stores only its SHA-256 hash,
/// so somebody who reads the database cannot activate an account.
/// </summary>
public sealed class UserActivationMailer(
    IEmailSender emailSender,
    IOptions<EmailOptions> emailOptions,
    TimeProvider timeProvider)
{
    /// <summary>
    /// Creates a new token on the user (an older link stops working) and returns the raw token.
    /// The caller saves the user.
    /// </summary>
    public string IssueToken(StudentHotelUserEntity user)
    {
        var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)); // 64 characters, URL-safe

        user.ActivationTokenHash = HashToken(rawToken);
        user.ActivationTokenExpiresAtUtc = timeProvider.GetUtcNow().UtcDateTime
            .AddHours(StudentHotelUserEntity.Constraints.ActivationTokenValidHours);

        return rawToken;
    }

    public static string HashToken(string rawToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

    public async Task SendAsync(StudentHotelUserEntity user, string rawToken, CancellationToken ct)
    {
        var link = $"{emailOptions.Value.LinkBaseUrl.TrimEnd('/')}/auth/activate?token={rawToken}";
        var name = WebUtility.HtmlEncode(user.Firstname);
        var hours = StudentHotelUserEntity.Constraints.ActivationTokenValidHours;

        // Both languages, because we do not know which one the user reads
        var body = $"""
            <p>Zdravo {name},</p>
            <p>za vas je otvoren korisnički račun u StudentHotel aplikaciji.
               Kliknite na link i postavite svoju lozinku. Link vrijedi {hours} sati.</p>
            <p><a href="{link}">Aktiviraj račun</a></p>
            <hr>
            <p>Hello {name},</p>
            <p>an account has been created for you in the StudentHotel app.
               Click the link and set your password. The link is valid for {hours} hours.</p>
            <p><a href="{link}">Activate account</a></p>
            <p style="color:#888">{link}</p>
            """;

        await emailSender.SendAsync(user.Email, "StudentHotel – aktivacija računa / account activation", body, ct);
    }
}
