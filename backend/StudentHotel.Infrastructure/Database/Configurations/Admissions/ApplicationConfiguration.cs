using StudentHotel.Domain.Entities.Admissions;

namespace StudentHotel.Infrastructure.Database.Configurations.Admissions;

public class ApplicationConfiguration : IEntityTypeConfiguration<ApplicationEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationEntity> builder)
    {
        builder
            .ToTable("Applications");

        builder
            .Property(x => x.HomeCity)
            .IsRequired()
            .HasMaxLength(ApplicationEntity.Constraints.HomeCityMaxLength);

        // 10.00 at most
        builder
            .Property(x => x.GradeAverage)
            .HasPrecision(4, 2);

        builder
            .Property(x => x.Points)
            .HasPrecision(6, 2);

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.ReviewNote)
            .HasMaxLength(ApplicationEntity.Constraints.ReviewNoteMaxLength);

        // Restrict everywhere: applications are history and are never removed together with their parent
        builder
            .HasOne(x => x.AdmissionCall)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.AdmissionCallId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Faculty)
            .WithMany()
            .HasForeignKey(x => x.FacultyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.ReviewedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // A student applies to the same call only once
        builder
            .HasIndex(x => new { x.AdmissionCallId, x.StudentId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
