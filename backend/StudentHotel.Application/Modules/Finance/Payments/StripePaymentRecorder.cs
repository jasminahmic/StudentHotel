namespace StudentHotel.Application.Modules.Finance.Payments;

/// <summary>
/// Saves a paid Stripe Checkout Session as a payment and marks the charge as paid.
/// Used by two handlers that can report the same payment: the student's return page
/// (ConfirmStripePayment) and the Stripe webhook. Recording is idempotent: a session
/// that is already saved is returned as it is, so a payment is never saved twice.
/// </summary>
public sealed class StripePaymentRecorder(IAppDbContext ctx, TimeProvider clock)
{
    public async Task<PaymentEntity> RecordAsync(StripeSessionInfo session, CancellationToken ct)
    {
        if (!session.IsPaid)
            throw new StudentHotelBusinessRuleException("payments.not_paid", "The Stripe payment is not completed.");

        var existing = await FindBySessionAsync(session.SessionId, ct);
        if (existing is not null)
            return existing;

        var charge = await ctx.MonthlyCharges
            .FirstOrDefaultAsync(x => x.Id == session.MonthlyChargeId, ct)
            ?? throw new StudentHotelNotFoundException("The charge for this payment was not found.");

        // The amount is set by our backend when the session is created, so a difference means
        // something is wrong; the charge is then left unpaid so a person can check it
        if (session.AmountPaid != charge.Amount)
            throw new StudentHotelBusinessRuleException("payments.amount_mismatch",
                $"Paid {session.AmountPaid:0.00}, but the charge is {charge.Amount:0.00}.");

        var now = clock.GetUtcNow().UtcDateTime;

        var payment = PaymentEntity.FromStripe(charge.Id, session.AmountPaid, session.SessionId, session.PaymentIntentId, now);
        ctx.Payments.Add(payment);

        // A charge that is already paid (e.g. reception marked a cash payment while the student
        // was paying online) keeps its first payment date. The extra payment is still saved,
        // so it shows in the payments list and can be refunded.
        if (charge.Status == ChargeStatus.Unpaid)
            charge.MarkAsPaid(now);

        try
        {
            await ctx.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // The return page and the webhook came at the same moment: the unique index on
            // StripeSessionId stopped the second insert, and the first one is the payment
            var saved = await FindBySessionAsync(session.SessionId, ct);
            if (saved is null)
                throw;

            return saved;
        }

        return payment;
    }

    private Task<PaymentEntity?> FindBySessionAsync(string sessionId, CancellationToken ct) =>
        ctx.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.StripeSessionId == sessionId, ct);
}
