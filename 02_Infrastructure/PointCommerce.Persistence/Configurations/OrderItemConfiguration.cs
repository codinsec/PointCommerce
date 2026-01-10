using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Orders;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for OrderItem entity.
/// </summary>
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.OrderId)
            .IsRequired();

        builder.HasIndex(oi => oi.OrderId);

        builder.Property(oi => oi.Sku)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(oi => oi.ProductName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(oi => oi.Quantity)
            .IsRequired();

        // UnitPrice as Money
        builder.OwnsOne(oi => oi.UnitPrice, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("UnitPrice")
                .IsRequired()
                .HasPrecision(18, 2);

            money.Property(m => m.Currency)
                .HasColumnName("UnitPriceCurrency")
                .IsRequired()
                .HasMaxLength(3);
        });

        builder.Property(oi => oi.TaxRate)
            .HasPrecision(5, 4)
            .HasDefaultValue(0m);

        // DiscountAmount as Money (nullable)
        builder.OwnsOne(oi => oi.DiscountAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("DiscountAmount")
                .HasPrecision(18, 2);

            money.Property(m => m.Currency)
                .HasColumnName("DiscountCurrency")
                .HasMaxLength(3);
        });
    }
}

