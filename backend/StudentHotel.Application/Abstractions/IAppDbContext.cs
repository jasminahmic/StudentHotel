using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Domain.Entities.Sales;

namespace StudentHotel.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<StudentHotelUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }

    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    DbSet<RoomEntity> Rooms { get; }
    DbSet<ContractEntity> Contracts { get; }
    DbSet<AbsenceNoticeEntity> AbsenceNotices { get; }
    DbSet<BlacklistEntryEntity> BlacklistEntries { get; }

    DbSet<MonthlyChargeEntity> MonthlyCharges { get; }
    DbSet<AppSettingsEntity> AppSettings { get; }
    DbSet<PaymentEntity> Payments { get; }

    DbSet<JobRunEntity> JobRuns { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}