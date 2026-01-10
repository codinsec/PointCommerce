using PointCommerce.Engine.Tenants;

namespace PointCommerce.API.Middleware;

/// <summary>
/// Middleware to resolve tenant from request (subdomain, header, or route).
/// </summary>
public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;

    public TenantResolutionMiddleware(
        RequestDelegate next,
        ILogger<TenantResolutionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        TenantContext tenantContext,
        ITenantResolver tenantResolver)
    {
        // Skip tenant resolution for admin endpoints
        if (context.Request.Path.StartsWithSegments("/api/admin"))
        {
            await _next(context);
            return;
        }

        // Try to resolve tenant from various sources
        string? tenantIdentifier = null;

        // 1. Try from subdomain (e.g., tenant1.pointcommerce.com)
        var host = context.Request.Host.Host;
        if (host.Contains('.'))
        {
            var subdomain = host.Split('.')[0];
            if (!string.Equals(subdomain, "www", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(subdomain, "api", StringComparison.OrdinalIgnoreCase))
            {
                tenantIdentifier = subdomain;
            }
        }

        // 2. Try from header (X-Tenant-Id or X-Tenant-Slug)
        if (string.IsNullOrWhiteSpace(tenantIdentifier))
        {
            tenantIdentifier = context.Request.Headers["X-Tenant-Slug"].FirstOrDefault() ??
                              context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        }

        // 3. Try from route (e.g., /api/customer/{tenantSlug}/...)
        if (string.IsNullOrWhiteSpace(tenantIdentifier) && 
            context.Request.Path.StartsWithSegments("/api/customer"))
        {
            var segments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments != null && segments.Length > 2)
            {
                tenantIdentifier = segments[2]; // /api/customer/{tenantSlug}/...
            }
        }

        // Resolve tenant if identifier found
        if (!string.IsNullOrWhiteSpace(tenantIdentifier))
        {
            try
            {
                var resolvedTenant = Guid.TryParse(tenantIdentifier, out var tenantId)
                    ? await tenantResolver.ResolveByIdAsync(tenantId, context.RequestAborted)
                    : await tenantResolver.ResolveAsync(tenantIdentifier, context.RequestAborted);

                if (resolvedTenant != null && resolvedTenant.IsSet)
                {
                    tenantContext.TenantId = resolvedTenant.TenantId;
                    tenantContext.SchemaName = resolvedTenant.SchemaName;
                    tenantContext.Slug = resolvedTenant.Slug;
                    
                    _logger.LogDebug(
                        "Tenant resolved: {TenantId} ({SchemaName})",
                        tenantContext.TenantId,
                        tenantContext.SchemaName);
                }
                else
                {
                    _logger.LogWarning("Tenant not found: {TenantIdentifier}", tenantIdentifier);
                    context.Response.StatusCode = 404;
                    await context.Response.WriteAsync("Tenant not found");
                    return;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving tenant: {TenantIdentifier}", tenantIdentifier);
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Error resolving tenant");
                return;
            }
        }
        else
        {
            // For customer endpoints, tenant is required
            if (context.Request.Path.StartsWithSegments("/api/customer"))
            {
                _logger.LogWarning("Tenant identifier not found in request");
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Tenant identifier is required");
                return;
            }
        }

        await _next(context);
    }
}

