using StudentHotel.Domain.Entities.Communication;

namespace StudentHotel.Infrastructure.Database.Configurations.Communication;

public class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder
            .ToTable("Notifications");

        builder
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.TitleMaxLength);

        builder
            .Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.MessageMaxLength);

        builder
            .Property(x => x.Type)
            .IsRequired();

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // "My notifications": one user's unread notifications first
        builder
            .HasIndex(x => new { x.UserId, x.IsRead });
    }
}
