using StudentHotel.Domain.Entities.Admissions;

namespace StudentHotel.Infrastructure.Database.Configurations.Admissions;

public class AdmissionCallConfiguration : IEntityTypeConfiguration<AdmissionCallEntity>
{
    public void Configure(EntityTypeBuilder<AdmissionCallEntity> builder)
    {
        builder
            .ToTable("AdmissionCalls");

        builder
            .Property(x => x.AcademicYear)
            .IsRequired()
            .HasMaxLength(AdmissionCallEntity.Constraints.AcademicYearMaxLength);

        builder
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(AdmissionCallEntity.Constraints.TitleMaxLength);

        builder
            .Property(x => x.OpenFromDate)
            .IsRequired();

        builder
            .Property(x => x.OpenToDate)
            .IsRequired();

        builder
            .HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
