using StudentHotel.Application.Modules.Finance.Payments.Commands.ConfirmStripe;
using StudentHotel.Application.Modules.Finance.Payments.Commands.MarkAsPaid;
using StudentHotel.Application.Modules.Finance.Payments.Commands.StartCheckout;
using StudentHotel.Application.Modules.Finance.Payments.Commands.StripeWebhook;
using StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;
using StudentHotel.Application.Modules.Finance.Payments.Queries.List;
using StudentHotel.Application.Modules.Finance.Payments.Queries.Summary;
using StudentHotel.Shared.Constants;
using System.Text;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Payments of monthly charges (story #11): students pay online with Stripe, reception and
/// admin see the payments (read-only), reception can record an exceptional cash payment,
/// and the kitchen can check whether a student has paid.
/// </summary>
[ApiController]
[Route("[controller]")]
public class PaymentsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// POST /Payments/checkout -> Stripe payment page for one of the student's own charges
    /// </summary>
    [HttpPost("checkout")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<StartStripeCheckoutResultDto> StartCheckout(StartStripeCheckoutCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }

    /// <summary>
    /// POST /Payments/confirm -> the student is back from Stripe; save the payment if it is paid
    /// </summary>
    [HttpPost("confirm")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<ConfirmStripePaymentResultDto> Confirm(ConfirmStripePaymentCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }

    /// <summary>
    /// POST /Payments/stripe-webhook -> called by Stripe (not by the app) when a payment is completed.
    /// No JWT: the Stripe-Signature header is checked instead.
    /// </summary>
    [HttpPost("stripe-webhook")]
    [AllowAnonymous]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> StripeWebhook(CancellationToken ct)
    {
        // The signature is calculated over the exact bytes Stripe sent, so the raw body is read
        // (the logging middleware has already rewound the stream to the start)
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var json = await reader.ReadToEndAsync(ct);

        await sender.Send(new HandleStripeWebhookCommand
        {
            Json = json,
            Signature = Request.Headers["Stripe-Signature"]
        }, ct);

        return Ok();
    }

    /// <summary>
    /// POST /Payments/charges/5/mark-paid -> reception records an exceptional cash payment
    /// </summary>
    [HttpPost("charges/{chargeId:int}/mark-paid")]
    [Authorize(Policy = AuthPolicies.Receptionist)]
    public async Task MarkAsPaid(int chargeId, MarkChargeAsPaidCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.MonthlyChargeId = chargeId;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpGet]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<PageResult<ListPaymentsQueryDto>> List([FromQuery] ListPaymentsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /Payments/summary -> paid and unpaid charges of the current month
    /// </summary>
    [HttpGet("summary")]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<GetPaymentsSummaryQueryDto> Summary(CancellationToken ct)
    {
        return await sender.Send(new GetPaymentsSummaryQuery(), ct);
    }

    /// <summary>
    /// GET /Payments/is-paid?studentId=5 (&amp;year=2026&amp;month=10) -> has the student paid
    /// for this month? For the kitchen (meals only for students who paid).
    /// </summary>
    [HttpGet("is-paid")]
    [Authorize(Policy = AuthPolicies.Staff)]
    public async Task<IsStudentPaidQueryDto> IsPaid([FromQuery] IsStudentPaidQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
