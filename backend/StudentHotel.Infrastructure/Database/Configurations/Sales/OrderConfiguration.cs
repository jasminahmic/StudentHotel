using StudentHotel.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;

namespace StudentHotel.Infrastructure.Database.Configurations.Sales;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder
            .ToTable("Oders");

        builder
            .Property(x => x.ReferenceNumber)
            .HasMaxLength(OrderEntity.Constraints.ReferenceMaxLength);

        builder
          .HasOne(x => x.StudentHotelUser)
          .WithMany() // ako nemamo navigaciju, onda stavimo samo WithMany()
          .HasForeignKey(x => x.StudentHotelUserId)
          .OnDelete(DeleteBehavior.Restrict);// Restrict — do not allow deleting a StudentHotelUser if it has Order

    }
}
