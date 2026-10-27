using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using StudentHotel.Application.Abstractions;
using StudentHotel.Shared.Options;

namespace StudentHotel.Infrastructure.Common;

/// <summary>
/// Sends e-mails with System.Net.Mail.
/// PickupDirectory set -> the e-mail is saved as an .eml file (open it with Outlook / Thunderbird).
/// Otherwise -> it is sent to the SMTP server from the settings.
/// </summary>
public sealed class SmtpEmailSender(IOptions<EmailOptions> options, IHostEnvironment env) : IEmailSender
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendAsync(string toAddress, string subject, string htmlBody, CancellationToken ct)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromAddress, _options.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(toAddress);

        using var client = CreateClient();
        await client.SendMailAsync(message, ct);
    }

    private SmtpClient CreateClient()
    {
        if (!string.IsNullOrWhiteSpace(_options.PickupDirectory))
        {
            // Relative path -> inside the API project folder
            var directory = Path.Combine(env.ContentRootPath, _options.PickupDirectory);
            Directory.CreateDirectory(directory);

            return new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                PickupDirectoryLocation = directory
            };
        }

        if (string.IsNullOrWhiteSpace(_options.Host))
            throw new InvalidOperationException("Email:Host is not set and there is no Email:PickupDirectory.");

        var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(_options.UserName))
            client.Credentials = new NetworkCredential(_options.UserName, _options.Password);

        return client;
    }
}
