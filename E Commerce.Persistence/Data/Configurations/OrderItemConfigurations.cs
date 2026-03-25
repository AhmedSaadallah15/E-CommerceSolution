using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Persistence.Data.Configurations;

public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(x => x.Price)
            .HasPrecision(8, 2);

        builder.OwnsOne(x => x.Product, o =>
        {
            o.Property(x => x.ProductName).HasMaxLength(100);
            o.Property(x => x.PictureUrl).HasMaxLength(200);
        });


        
    }
}
