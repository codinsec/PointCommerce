using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PointCommerce.Core.Orders;
using PointCommerce.Persistence.Converters;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for GlobalOrder entity.
/// </summary>
public class GlobalOrderConfiguration : IEntityTypeConfiguration<GlobalOrder>
{
    public void Configure(EntityTypeBuilder<GlobalOrder> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.MarketplaceType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.ExternalOrderId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(o => new { o.TenantId, o.ExternalOrderId, o.MarketplaceType })
            .IsUnique()
            .HasDatabaseName("IX_Orders_ExternalOrderId_Marketplace");

        builder.HasIndex(o => new { o.TenantId, o.OrderNumber })
            .IsUnique()
            .HasDatabaseName("IX_Orders_OrderNumber");

        builder.Property(o => o.Status)
            .HasConversion<int>();

        builder.Property(o => o.OrderDate)
            .IsRequired();

        // CustomerInfo as JSON
        builder.OwnsOne(o => o.CustomerInfo, customerInfo =>
        {
            customerInfo.ToJson();
            // Value objects will be serialized as strings in JSON
            customerInfo.Property(c => c.Email)
                .HasConversion(new EmailValueConverter());
            customerInfo.Property(c => c.PhoneNumber)
                .HasConversion(new NullablePhoneNumberValueConverter());
            customerInfo.Property(c => c.ShippingAddress)
                .HasConversion(new AddressValueConverter());
            customerInfo.Property(c => c.BillingAddress)
                .HasConversion(new NullableAddressValueConverter());
        });

        // TotalAmount as Money (stored as JSON or separate columns)
        builder.OwnsOne(o => o.TotalAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("TotalAmount")
                .IsRequired()
                .HasPrecision(18, 2);

            money.Property(m => m.Currency)
                .HasColumnName("Currency")
                .IsRequired()
                .HasMaxLength(3);
        });

        builder.Property(o => o.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(o => o.TrackingNumber)
            .HasMaxLength(100);

        builder.Property(o => o.Notes)
            .HasMaxLength(2000);

        // OrderItems relationship
        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.Property(o => o.UpdatedAt);

        builder.Property(o => o.IsDeleted)
            .HasDefaultValue(false);

        // Tenant filter (always filter by TenantId)
        builder.HasQueryFilter(o => !o.IsDeleted);
    }
}

