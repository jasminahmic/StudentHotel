using StudentHotel.Application.Abstractions;
using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Domain.Entities.Sales;

namespace StudentHotel.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<ProductCategoryEntity> ProductCategories => Set<ProductCategoryEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<StudentHotelUserEntity> Users => Set<StudentHotelUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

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