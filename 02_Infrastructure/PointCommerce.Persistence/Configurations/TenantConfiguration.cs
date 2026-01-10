using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PointCommerce.Core.Tenants;

namespace PointCommerce.Persistence.Configurations;

/// <summary>
/// Entity configuration for Tenant entity.
/// </summary>
public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.Slug)
            .IsUnique();

        builder.Property(t => t.SchemaName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.SchemaName)
            .IsUnique();

        builder.Property(t => t.Status)
            .HasConversion<int>();

        builder.Property(t => t.Configuration)
            .HasColumnType("jsonb");

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.UpdatedAt);

        builder.Property(t => t.IsDeleted)
            .HasDefaultValue(false);

        // Note: Tenant table is in public schema (not tenant-specific)
        // All other entities are in tenant-specific schemas
    }
}

