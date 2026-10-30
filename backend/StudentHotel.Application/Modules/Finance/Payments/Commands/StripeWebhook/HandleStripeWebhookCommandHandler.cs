namespace StudentHotel.Application.Modules.Finance.Payments.Commands.StripeWebhook;

public sealed class HandleStripeWebhookCommandHandler(IStripePaymentGateway gateway, StripePaymentRecorder recorder)
    : IRequestHandler<HandleStripeWebhookCommand>
{
    public async Task Handle(HandleStripeWebhookCommand request, CancellationToken ct)
    {
        // Throws when the signature is wrong or the webhook secret is not set
        var session = gateway.ReadPaidSessionFromWebhook(request.Json, request.Signature);

        // Other events (or a session that is not paid yet) need no action
        if (session is null)
            return;

        await recorder.RecordAsync(session, ct);
    }
}
