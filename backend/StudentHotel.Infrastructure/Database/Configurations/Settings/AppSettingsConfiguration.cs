using StudentHotel.Domain.Entities.Settings;

namespace StudentHotel.Infrastructure.Database.Configurations.Settings;

public class AppSettingsConfiguration : IEntityTypeConfiguration<AppSettingsEntity>
{
    public void Configure(EntityTypeBuilder<AppSettingsEntity> builder)
    {
        builder
            .ToTable("AppSettings");

        builder
            .Property(x => x.MonthlyPrice)
            .IsRequired();

        builder
            .Property(x => x.DueDay)
            .IsRequired();
    }
}
