using StudentHotel.Domain.Entities.Finance;

namespace StudentHotel.Infrastructure.Database.Configurations.Finance;

public class MonthlyChargeConfiguration : IEntityTypeConfiguration<MonthlyChargeEntity>
{
    public void Configure(EntityTypeBuilder<MonthlyChargeEntity> builder)
    {
        builder
            .ToTable("MonthlyCharges");

        builder
            .Property(x => x.Year)
            .IsRequired();

        builder
            .Property(x => x.Month)
            .IsRequired();

        builder
            .Property(x => x.Amount)
            .IsRequired();

        builder
            .Property(x => x.DueDate)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        // Restrict: a contract with charges cannot be removed from the database
        builder
            .HasOne(x => x.Contract)
            .WithMany()
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        // One charge per contract per month. The handler skips existing charges first;
        // the index is the safety net if charges are generated twice at the same moment.
        builder
            .HasIndex(x => new { x.ContractId, x.Year, x.Month })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_MonthlyCharges_ContractId_Period");

        // Fast "unpaid this month" list
        builder
            .HasIndex(x => new { x.Year, x.Month, x.Status });
    }
}
