using StudentHotel.Domain.Entities.Kitchen;

namespace StudentHotel.Infrastructure.Database.Configurations.Kitchen;

public class MealCardConfiguration : IEntityTypeConfiguration<MealCardEntity>
{
    public void Configure(EntityTypeBuilder<MealCardEntity> builder)
    {
        builder
            .ToTable("MealCards");

        builder
            .Property(x => x.CardNumber)
            .IsRequired()
            .HasMaxLength(MealCardEntity.Constraints.CardNumberMaxLength);

        builder
            .Property(x => x.BlockedReason)
            .HasMaxLength(MealCardEntity.Constraints.BlockedReasonMaxLength);

        builder
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => x.CardNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // A student has only one active card: a lost card is blocked and a new one is issued
        builder
            .HasIndex(x => x.StudentId)
            .IsUnique()
            .HasFilter("[IsActive] = 1 AND [IsDeleted] = 0")
            .HasDatabaseName("IX_MealCards_StudentId_Active");
    }
}
