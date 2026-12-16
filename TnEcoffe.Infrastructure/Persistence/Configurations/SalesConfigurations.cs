using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TnEcoffe.Domain.Entities.Sales;

namespace TnEcoffe.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("orders", "sales", t => t.HasCheckConstraint("ck_orders_total", "total >= 0"));

        b.Property(x => x.Code).HasMaxLength(12);
        b.Property(x => x.CustomerName).HasMaxLength(100);
        b.Property(x => x.Phone).HasMaxLength(15);
        b.Property(x => x.Note).HasMaxLength(300);

        b.HasMany(x => x.Items).WithOne().HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => x.Code).IsUnique();
        b.HasIndex(x => x.Phone);
        b.HasIndex(x => new { x.Status, x.CreatedAt });
    }
}

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("order_items", "sales", t =>
        {
            t.HasCheckConstraint("ck_order_items_quantity", "quantity > 0");
            t.HasCheckConstraint("ck_order_items_unit_price", "unit_price >= 0");
        });

        b.Property(x => x.ProductName).HasMaxLength(150);
        b.Property(x => x.VariantName).HasMaxLength(50);
        b.Property(x => x.Note).HasMaxLength(200);
    }
}
