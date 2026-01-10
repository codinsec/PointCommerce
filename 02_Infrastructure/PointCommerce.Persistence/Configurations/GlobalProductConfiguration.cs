using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Products;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for GlobalProduct entity.
/// </summary>
public class GlobalProductConfiguration : IEntityTypeConfiguration<GlobalProduct>
{
    public void Configure(EntityTypeBuilder<GlobalProduct> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.MasterSku)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(p => new { p.TenantId, p.MasterSku })
            .IsUnique()
            .HasDatabaseName("IX_Products_MasterSku");

        builder.Property(p => p.Barcode)
            .HasMaxLength(100);

        builder.HasIndex(p => new { p.TenantId, p.Barcode })
            .IsUnique()
            .HasFilter("[Barcode] IS NOT NULL")
            .HasDatabaseName("IX_Products_Barcode");

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.Description)
            .HasColumnType("text");

        builder.Property(p => p.Brand)
            .HasMaxLength(200);

        // BasePrice as Money
        builder.OwnsOne(p => p.BasePrice, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("BasePrice")
                .IsRequired()
                .HasPrecision(18, 2);

            money.Property(m => m.Currency)
                .HasColumnName("BasePriceCurrency")
                .IsRequired()
                .HasMaxLength(3);
        });

        // Attributes as JSON
        builder.Property(p => p.Attributes)
            .HasColumnType("jsonb");

        // Variants relationship
        builder.HasMany(p => p.Variants)
            .WithOne()
            .HasForeignKey(pv => pv.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Category mappings relationship
        builder.HasMany(p => p.MarketplaceCategoryMappings)
            .WithOne()
            .HasForeignKey(cm => cm.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Dimensions as JSON
        builder.OwnsOne(p => p.Dimensions, dimensions =>
        {
            dimensions.ToJson();
        });

        builder.Property(p => p.Weight)
            .HasPrecision(10, 3);

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        builder.Property(p => p.IsDeleted)
            .HasDefaultValue(false);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

