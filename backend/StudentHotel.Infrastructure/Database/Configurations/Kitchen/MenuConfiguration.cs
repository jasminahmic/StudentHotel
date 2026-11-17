using StudentHotel.Domain.Entities.Kitchen;

namespace StudentHotel.Infrastructure.Database.Configurations.Kitchen;

public class MenuConfiguration : IEntityTypeConfiguration<MenuEntity>
{
    public void Configure(EntityTypeBuilder<MenuEntity> builder)
    {
        builder
            .ToTable("Menus");

        builder
            .Property(x => x.Date)
            .IsRequired();

        builder
            .Property(x => x.MealType)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(MenuEntity.Constraints.NoteMaxLength);

        builder
            .HasOne(x => x.Meal)
            .WithMany()
            .HasForeignKey(x => x.MealId)
            .OnDelete(DeleteBehavior.Restrict);

        // One meal per date and meal type (one breakfast, one lunch, one dinner a day)
        builder
            .HasIndex(x => new { x.Date, x.MealType })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
