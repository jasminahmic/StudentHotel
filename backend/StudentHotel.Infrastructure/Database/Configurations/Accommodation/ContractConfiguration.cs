using StudentHotel.Domain.Entities.Accommodation;

namespace StudentHotel.Infrastructure.Database.Configurations.Accommodation;

public class ContractConfiguration : IEntityTypeConfiguration<ContractEntity>
{
    public void Configure(EntityTypeBuilder<ContractEntity> builder)
    {
        builder
            .ToTable("Contracts");

        builder
            .Property(x => x.StartDate)
            .IsRequired();

        builder
            .Property(x => x.PlannedEndDate)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(ContractEntity.Constraints.NoteMaxLength);

        builder
            .Property(x => x.EndNote)
            .HasMaxLength(ContractEntity.Constraints.NoteMaxLength);

        // Restrict: a student or room with contracts cannot be removed from the database
        builder
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Room)
            .WithMany(x => x.Contracts)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // A student can have only one active contract. The handler checks this first;
        // the index is the safety net if two receptionists save at the same moment.
        builder
            .HasIndex(x => x.StudentId)
            .IsUnique()
            .HasFilter($"[Status] = {(int)ContractStatus.Active} AND [IsDeleted] = 0")
            .HasDatabaseName("IX_Contracts_StudentId_Active");

        // Fast "how many beds are taken in this room" count
        builder
            .HasIndex(x => new { x.RoomId, x.Status });
    }
}
