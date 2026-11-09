using StudentHotel.Application.Abstractions;
using StudentHotel.Domain.Entities.Jobs;

namespace StudentHotel.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<StudentHotelUserEntity> Users => Set<StudentHotelUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    public DbSet<RoomEntity> Rooms => Set<RoomEntity>();
    public DbSet<ContractEntity> Contracts => Set<ContractEntity>();
    public DbSet<AbsenceNoticeEntity> AbsenceNotices => Set<AbsenceNoticeEntity>();
    public DbSet<BlacklistEntryEntity> BlacklistEntries => Set<BlacklistEntryEntity>();

    public DbSet<MonthlyChargeEntity> MonthlyCharges => Set<MonthlyChargeEntity>();
    public DbSet<AppSettingsEntity> AppSettings => Set<AppSettingsEntity>();
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();

    public DbSet<JobRunEntity> JobRuns => Set<JobRunEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}