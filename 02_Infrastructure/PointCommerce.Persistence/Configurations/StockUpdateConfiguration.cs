using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Inventory;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for StockUpdate entity.
/// </summary>
public class StockUpdateConfiguration : IEntityTypeConfiguration<StockUpdate>
{
    public void Configure(EntityTypeBuilder<StockUpdate> builder)
    {
        builder.ToTable("StockUpdates");

        builder.HasKey(su => su.Id);

        builder.Property(su => su.Sku)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(su => new { su.TenantId, su.Sku, su.WarehouseId });

        builder.Property(su => su.WarehouseId)
            .IsRequired();

        builder.Property(su => su.Quantity)
            .IsRequired();

        builder.Property(su => su.OperationType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(su => su.ReferenceId);

        builder.Property(su => su.ReferenceType)
            .HasMaxLength(100);

        builder.Property(su => su.Notes)
            .HasMaxLength(1000);

        builder.Property(su => su.StockAfterUpdate);

        builder.Property(su => su.CreatedAt)
            .IsRequired();

        builder.Property(su => su.UpdatedAt);

        builder.Property(su => su.IsDeleted)
            .HasDefaultValue(false);

        builder.HasQueryFilter(su => !su.IsDeleted);
    }
}

