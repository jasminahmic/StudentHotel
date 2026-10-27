namespace StudentHotel.Infrastructure.Database.Configurations.Identity;

public sealed class UserEntityConfiguration : IEntityTypeConfiguration<StudentHotelUserEntity>
{
    public void Configure(EntityTypeBuilder<StudentHotelUserEntity> b)
    {
        b.ToTable("Users");

        b.HasKey(x => x.Id);

        // Unique among users that are not deleted (delete is a soft delete)
        b.HasIndex(x => x.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(StudentHotelUserEntity.Constraints.EmailMaxLength);

        b.Property(x => x.Firstname)
            .IsRequired()
            .HasMaxLength(StudentHotelUserEntity.Constraints.NameMaxLength);

        b.Property(x => x.Lastname)
            .IsRequired()
            .HasMaxLength(StudentHotelUserEntity.Constraints.NameMaxLength);

        // Empty string until the account is activated
        b.Property(x => x.PasswordHash)
            .IsRequired();

        // Activation token: SHA-256 hash as hex = 64 characters
        b.Property(x => x.ActivationTokenHash)
            .HasMaxLength(64);

        b.HasIndex(x => x.ActivationTokenHash);

        // Roles
        b.Property(x => x.IsAdmin)
            .HasDefaultValue(false);

        b.Property(x => x.IsReceptionist)
            .HasDefaultValue(false);

        b.Property(x => x.IsStudent)
            .HasDefaultValue(false);

        b.Property(x => x.IsKitchenStaff)
            .HasDefaultValue(false);

        b.Property(x => x.TokenVersion)
            .HasDefaultValue(0);

        b.Property(x => x.IsEnabled)
            .HasDefaultValue(true);

        // Navigation
        b.HasMany(x => x.RefreshTokens)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId);
    }
}