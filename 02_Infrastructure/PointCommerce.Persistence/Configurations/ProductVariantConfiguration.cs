using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Products;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for ProductVariant entity.
/// </summary>
public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");

        builder.HasKey(pv => pv.Id);

        builder.Property(pv => pv.ProductId)
            .IsRequired();

        builder.HasIndex(pv => pv.ProductId);

        builder.Property(pv => pv.Sku)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(pv => new { pv.ProductId, pv.Sku })
            .IsUnique()
            .HasDatabaseName("IX_ProductVariants_Sku");

        builder.Property(pv => pv.Barcode)
            .HasMaxLength(100);

        // AttributeValues as JSON
        builder.Property(pv => pv.AttributeValues)
            .HasColumnType("jsonb");

        builder.Property(pv => pv.Price)
            .HasPrecision(18, 2);
    }
}

