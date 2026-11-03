using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Infrastructure.Database.Configurations.Jobs;

public class JobRunConfiguration : IEntityTypeConfiguration<JobRunEntity>
{
    public void Configure(EntityTypeBuilder<JobRunEntity> builder)
    {
        builder
            .ToTable("JobRuns");

        builder
            .Property(x => x.JobKey)
            .IsRequired()
            .HasMaxLength(JobRunEntity.Constraints.JobKeyMaxLength);

        builder
            .Property(x => x.Trigger)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.StartedAtUtc)
            .IsRequired();

        builder
            .Property(x => x.Error)
            .HasMaxLength(JobRunEntity.Constraints.ErrorMaxLength);

        // Restrict: the history keeps who started a run
        builder
            .HasOne(x => x.StartedByUser)
            .WithMany()
            .HasForeignKey(x => x.StartedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // The scheduler and the status page ask "latest run of this job" every minute
        builder
            .HasIndex(x => new { x.JobKey, x.StartedAtUtc });
    }
}
