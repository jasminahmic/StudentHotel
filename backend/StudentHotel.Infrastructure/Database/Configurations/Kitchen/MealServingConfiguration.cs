using StudentHotel.Domain.Entities.Kitchen;

namespace StudentHotel.Infrastructure.Database.Configurations.Kitchen;

public class MealServingConfiguration : IEntityTypeConfiguration<MealServingEntity>
{
    public void Configure(EntityTypeBuilder<MealServingEntity> builder)
    {
        builder
            .ToTable("MealServings");

        builder
            .Property(x => x.ServedAtUtc)
            .IsRequired();

        builder
            .HasOne(x => x.MealCard)
            .WithMany()
            .HasForeignKey(x => x.MealCardId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Menu)
            .WithMany()
            .HasForeignKey(x => x.MenuId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.ServedByUser)
            .WithMany()
            .HasForeignKey(x => x.ServedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // A card gets each meal only once
        builder
            .HasIndex(x => new { x.MealCardId, x.MenuId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
