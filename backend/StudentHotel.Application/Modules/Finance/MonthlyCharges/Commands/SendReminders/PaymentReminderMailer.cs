using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using StudentHotel.Shared.Options;

namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;

/// <summary>
/// The "please pay" e-mail: a table of the student's overdue charges and a link to
/// "My charges", where they can pay online with Stripe. Same layout as the activation e-mail
/// (both languages, because we do not know which one the student reads).
/// </summary>
public sealed class PaymentReminderMailer(IEmailSender emailSender, IOptions<EmailOptions> emailOptions)
{
    private static readonly CultureInfo Bosnian = CultureInfo.GetCultureInfo("bs-Latn-BA");

    public async Task SendAsync(StudentHotelUserEntity student, IReadOnlyList<MonthlyChargeEntity> charges, CancellationToken ct)
    {
        var link = $"{emailOptions.Value.LinkBaseUrl.TrimEnd('/')}/student/charges";
        var name = WebUtility.HtmlEncode(student.Firstname);
        var total = charges.Sum(x => x.Amount).ToString("N2", Bosnian);

        var body = $"""
            <p>Zdravo {name},</p>
            <p>imate neplaćene mjesečne obaveze kojima je rok plaćanja prošao:</p>
            {ChargesTable(charges, "Mjesec", "Iznos", "Rok plaćanja", Bosnian)}
            <p>Ukupno: <b>{total} KM</b>. Možete platiti online karticom na stranici
               <a href="{link}">Moje obaveze</a>, ili na recepciji.</p>
            <hr>
            <p>Hello {name},</p>
            <p>you have unpaid monthly charges whose due date has passed:</p>
            {ChargesTable(charges, "Month", "Amount", "Due date", CultureInfo.GetCultureInfo("en-GB"))}
            <p>Total: <b>{total} KM</b>. You can pay online by card on the
               <a href="{link}">My charges</a> page, or at the reception.</p>
            <p style="color:#888">{link}</p>
            """;

        await emailSender.SendAsync(student.Email, "StudentHotel – podsjetnik za plaćanje / payment reminder", body, ct);
    }

    private static string ChargesTable(IReadOnlyList<MonthlyChargeEntity> charges, string month, string amount, string dueDate, CultureInfo culture)
    {
        var rows = new StringBuilder();

        foreach (var c in charges)
        {
            var period = new DateTime(c.Year, c.Month, 1).ToString("MMMM yyyy", culture);
            rows.Append($"""<tr><td>{period}</td><td style="text-align:right">{c.Amount.ToString("N2", culture)} KM</td><td>{c.DueDate.ToString("dd.MM.yyyy", culture)}</td></tr>""");
        }

        return $"""
            <table cellpadding="6" style="border-collapse:collapse;border:1px solid #ddd">
              <tr style="background:#eef6f5"><th align="left">{month}</th><th align="right">{amount}</th><th align="left">{dueDate}</th></tr>
              {rows}
            </table>
            """;
    }
}
