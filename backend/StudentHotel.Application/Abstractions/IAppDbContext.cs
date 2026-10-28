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

    Task<int> SaveChangesAsync(CancellationToken ct);
}