namespace StudentHotel.Infrastructure.Database.Configurations.Accommodation;

public class BlacklistEntryConfiguration : IEntityTypeConfiguration<BlacklistEntryEntity>
{
    public void Configure(EntityTypeBuilder<BlacklistEntryEntity> builder)
    {
        builder
            .ToTable("BlacklistEntries");

        builder
            .Property(x => x.Category)
            .IsRequired();

        builder
            .Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(BlacklistEntryEntity.Constraints.ReasonMaxLength);

        builder
            .Property(x => x.LiftNote)
            .HasMaxLength(BlacklistEntryEntity.Constraints.LiftNoteMaxLength);

        // Restrict: a user with blacklist entries cannot be removed from the database
        builder
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.AddedByUser)
            .WithMany()
            .HasForeignKey(x => x.AddedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.LiftedByUser)
            .WithMany()
            .HasForeignKey(x => x.LiftedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // A student can have only one active entry. The handler checks this first;
        // the index is the safety net if two people save at the same moment.
        builder
            .HasIndex(x => x.StudentId)
            .IsUnique()
            .HasFilter("[LiftedAtUtc] IS NULL AND [IsDeleted] = 0")
            .HasDatabaseName("IX_BlacklistEntries_StudentId_Active");
    }
}
