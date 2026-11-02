namespace StudentHotel.Infrastructure.Database.Configurations.Accommodation;

public class AbsenceNoticeConfiguration : IEntityTypeConfiguration<AbsenceNoticeEntity>
{
    public void Configure(EntityTypeBuilder<AbsenceNoticeEntity> builder)
    {
        builder
            .ToTable("AbsenceNotices");

        builder
            .Property(x => x.LeaveDate)
            .IsRequired();

        builder
            .Property(x => x.ReturnDate)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(AbsenceNoticeEntity.Constraints.NoteMaxLength);

        // Restrict: a contract with notices cannot be removed from the database
        builder
            .HasOne(x => x.Contract)
            .WithMany()
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        // Fast "who is away today" list
        builder
            .HasIndex(x => new { x.LeaveDate, x.ReturnDate });
    }
}
