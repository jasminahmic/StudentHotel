using StudentHotel.Domain.Entities.Kitchen;

namespace StudentHotel.Infrastructure.Database.Configurations.Kitchen;

public class MealConfiguration : IEntityTypeConfiguration<MealEntity>
{
    public void Configure(EntityTypeBuilder<MealEntity> builder)
    {
        builder
            .ToTable("Meals");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(MealEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.MealType)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(MealEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.Allergens)
            .HasMaxLength(MealEntity.Constraints.AllergensMaxLength);
    }
}
