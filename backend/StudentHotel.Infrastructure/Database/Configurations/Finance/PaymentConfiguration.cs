using StudentHotel.Domain.Entities.Finance;

namespace StudentHotel.Infrastructure.Database.Configurations.Finance;

public class PaymentConfiguration : IEntityTypeConfiguration<PaymentEntity>
{
    public void Configure(EntityTypeBuilder<PaymentEntity> builder)
    {
        builder
            .ToTable("Payments");

        builder
            .Property(x => x.Amount)
            .IsRequired();

        builder
            .Property(x => x.Method)
            .IsRequired();

        builder
            .Property(x => x.PaidAtUtc)
            .IsRequired();

        builder
            .Property(x => x.StripeSessionId)
            .HasMaxLength(PaymentEntity.Constraints.StripeIdMaxLength);

        builder
            .Property(x => x.StripePaymentIntentId)
            .HasMaxLength(PaymentEntity.Constraints.StripeIdMaxLength);

        builder
            .Property(x => x.Note)
            .HasMaxLength(PaymentEntity.Constraints.NoteMaxLength);

        // Restrict: a charge with payments cannot be removed from the database
        builder
            .HasOne(x => x.MonthlyCharge)
            .WithMany()
            .HasForeignKey(x => x.MonthlyChargeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.RecordedByUser)
            .WithMany()
            .HasForeignKey(x => x.RecordedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // One payment per Stripe session: the return page and the webhook can both report
        // the same payment, and the second one must not be saved again
        builder
            .HasIndex(x => x.StripeSessionId)
            .IsUnique()
            .HasFilter("[StripeSessionId] IS NOT NULL AND [IsDeleted] = 0");

        // Payments list: newest first, filter by date
        builder
            .HasIndex(x => x.PaidAtUtc);
    }
}
