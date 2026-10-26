using StudentHotel.Domain.Entities.Accommodation;

namespace StudentHotel.Infrastructure.Database.Configurations.Accommodation;

public class RoomConfiguration : IEntityTypeConfiguration<RoomEntity>
{
    public void Configure(EntityTypeBuilder<RoomEntity> builder)
    {
        builder
            .ToTable("Rooms");

        builder
            .Property(x => x.RoomNumber)
            .IsRequired()
            .HasMaxLength(RoomEntity.Constraints.RoomNumberMaxLength);

        // Unique among rooms that are not deleted (delete is a soft delete)
        builder
            .HasIndex(x => x.RoomNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .Property(x => x.Floor)
            .IsRequired();

        builder
            .Property(x => x.Capacity)
            .IsRequired();

        builder
            .Property(x => x.IsActive)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(RoomEntity.Constraints.NoteMaxLength);
    }
}
