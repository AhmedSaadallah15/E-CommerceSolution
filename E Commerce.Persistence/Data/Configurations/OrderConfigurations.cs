using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Configurations;

public class OrderConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(x => x.SubTotal)
            .HasPrecision(8,2);

        builder.OwnsOne(x=>x.Address , o =>
        {
            o.Property(x => x.FirstName).HasMaxLength(50);
            o.Property(x => x.LastName).HasMaxLength(50);
            o.Property(x => x.City).HasMaxLength(50);
            o.Property(x => x.Street).HasMaxLength(50);
            o.Property(x => x.Country).HasMaxLength(50);
        });


    }
}
