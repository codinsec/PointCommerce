using PointCommerce.Core.Common;

namespace PointCommerce.Core.Tenants;

/// <summary>
/// Represents a tenant in the multi-tenant system.
/// Each tenant has its own database schema for data isolation.
/// </summary>
public class Tenant : BaseEntity
{
    /// <summary>
    /// Tenant name (company/organization name)
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Tenant slug (URL-friendly identifier)
    /// Used for subdomain routing and schema naming
    /// </summary>
    public required string Slug { get; set; }

    /// <summary>
    /// Database schema name for this tenant
    /// Format: tenant_{slug} or tenant_{id}
    /// </summary>
    public required string SchemaName { get; set; }

    /// <summary>
    /// Tenant status (Active, Suspended, Inactive)
    /// </summary>
    public TenantStatus Status { get; set; } = TenantStatus.Active;

    /// <summary>
    /// Subscription plan identifier
    /// </summary>
    public string? SubscriptionPlanId { get; set; }

    /// <summary>
    /// Subscription expiration date
    /// </summary>
    public DateTime? SubscriptionExpiresAt { get; set; }

    /// <summary>
    /// Maximum number of orders allowed per month (null = unlimited)
    /// </summary>
    public int? MonthlyOrderLimit { get; set; }

    /// <summary>
    /// Maximum number of products allowed (null = unlimited)
    /// </summary>
    public int? ProductLimit { get; set; }

    /// <summary>
    /// Tenant configuration settings (JSON format)
    /// </summary>
    public string? Configuration { get; set; }

    /// <summary>
    /// Onboarding completion date
    /// </summary>
    public DateTime? OnboardedAt { get; set; }

    /// <summary>
    /// Checks if tenant subscription is active
    /// </summary>
    public bool IsSubscriptionActive()
    {
        if (SubscriptionExpiresAt == null)
            return true;

        return SubscriptionExpiresAt.Value > DateTime.UtcNow;
    }

    /// <summary>
    /// Checks if tenant is active and subscription is valid
    /// </summary>
    public bool IsActive()
    {
        return Status == TenantStatus.Active && IsSubscriptionActive();
    }
}

/// <summary>
/// Tenant status enumeration
/// </summary>
public enum TenantStatus
{
    /// <summary>
    /// Tenant is active and operational
    /// </summary>
    Active = 1,

    /// <summary>
    /// Tenant is suspended (temporarily disabled)
    /// </summary>
    Suspended = 2,

    /// <summary>
    /// Tenant is inactive (deactivated)
    /// </summary>
    Inactive = 3
}

