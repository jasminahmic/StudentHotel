using StudentHotel.Domain.Entities.Admissions;

namespace StudentHotel.Infrastructure.Database.Configurations.Admissions;

public class ApplicationDocumentConfiguration : IEntityTypeConfiguration<ApplicationDocumentEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationDocumentEntity> builder)
    {
        builder
            .ToTable("ApplicationDocuments");

        builder
            .Property(x => x.DocumentType)
            .IsRequired();

        builder
            .Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(ApplicationDocumentEntity.Constraints.FileNameMaxLength);

        builder
            .Property(x => x.StoragePath)
            .IsRequired()
            .HasMaxLength(ApplicationDocumentEntity.Constraints.StoragePathMaxLength);

        builder
            .Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(ApplicationDocumentEntity.Constraints.ContentTypeMaxLength);

        builder
            .HasOne(x => x.Application)
            .WithMany(x => x.Documents)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
