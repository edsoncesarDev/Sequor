using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sequor.Domain.Entities;

namespace Sequor.Infrastructure.DataAccess.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.OrderCode);

        builder.HasOne(o => o.Product)
            .WithMany()
            .HasForeignKey(o => o.ProductCode);
    }
}
