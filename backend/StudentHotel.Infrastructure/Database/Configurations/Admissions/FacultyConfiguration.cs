using StudentHotel.Domain.Entities.Admissions;

namespace StudentHotel.Infrastructure.Database.Configurations.Admissions;

public class FacultyConfiguration : IEntityTypeConfiguration<FacultyEntity>
{
    public void Configure(EntityTypeBuilder<FacultyEntity> builder)
    {
        builder
            .ToTable("Faculties");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(FacultyEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.ShortName)
            .IsRequired()
            .HasMaxLength(FacultyEntity.Constraints.ShortNameMaxLength);

        builder
            .Property(x => x.City)
            .HasMaxLength(FacultyEntity.Constraints.CityMaxLength);

        // A lookup value is stored only once
        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
