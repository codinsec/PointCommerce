using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Inventory;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for StockReservation entity.
/// </summary>
public class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
{
    public void Configure(EntityTypeBuilder<StockReservation> builder)
    {
        builder.ToTable("StockReservations");

        builder.HasKey(sr => sr.Id);

        builder.Property(sr => sr.Sku)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(sr => new { sr.TenantId, sr.Sku, sr.WarehouseId });

        builder.Property(sr => sr.WarehouseId)
            .IsRequired();

        builder.Property(sr => sr.ReservedQuantity)
            .IsRequired();

        builder.Property(sr => sr.OrderId)
            .IsRequired();

        builder.HasIndex(sr => sr.OrderId);

        builder.Property(sr => sr.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(sr => sr.ExpiresAt);

        builder.Property(sr => sr.CreatedAt)
            .IsRequired();

        builder.Property(sr => sr.UpdatedAt);

        builder.Property(sr => sr.IsDeleted)
            .HasDefaultValue(false);

        builder.HasQueryFilter(sr => !sr.IsDeleted && sr.Status == ReservationStatus.Active);
    }
}

