using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Products;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for CategoryMapping entity.
/// </summary>
public class CategoryMappingConfiguration : IEntityTypeConfiguration<CategoryMapping>
{
    public void Configure(EntityTypeBuilder<CategoryMapping> builder)
    {
        builder.ToTable("CategoryMappings");

        builder.HasKey(cm => cm.Id);

        builder.Property(cm => cm.ProductId)
            .IsRequired();

        builder.HasIndex(cm => cm.ProductId);

        builder.Property(cm => cm.LocalCategoryId)
            .IsRequired();

        builder.Property(cm => cm.MarketplaceType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(cm => cm.MarketplaceCategoryId)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cm => cm.MarketplaceCategoryName)
            .HasMaxLength(500);

        builder.HasIndex(cm => new { cm.ProductId, cm.MarketplaceType })
            .IsUnique()
            .HasDatabaseName("IX_CategoryMappings_Product_Marketplace");

        builder.Property(cm => cm.IsActive)
            .HasDefaultValue(true);
    }
}

