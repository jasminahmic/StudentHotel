namespace StudentHotel.Application.Abstractions;

/// <summary>
/// Sends e-mails. The implementation (SMTP or a pickup folder) lives in Infrastructure.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(string toAddress, string subject, string htmlBody, CancellationToken ct);
}
