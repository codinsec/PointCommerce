using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace PointCommerce.Persistence.Interceptors;

/// <summary>
/// EF Core interceptor for multi-tenant schema isolation.
/// Automatically sets the correct PostgreSQL schema (search_path) for each tenant.
/// </summary>
public class TenantSchemaInterceptor : DbCommandInterceptor
{
    private readonly ITenantContextAccessor _tenantContextAccessor;

    public TenantSchemaInterceptor(ITenantContextAccessor tenantContextAccessor)
    {
        _tenantContextAccessor = tenantContextAccessor;
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        SetSchema(command);
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        SetSchema(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        SetSchema(command);
        return base.NonQueryExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        SetSchema(command);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        SetSchema(command);
        return base.ScalarExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        SetSchema(command);
        return base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }

    private void SetSchema(DbCommand command)
    {
        var schemaName = _tenantContextAccessor.GetCurrentSchema();

        if (!string.IsNullOrWhiteSpace(schemaName))
        {
            // Set PostgreSQL search_path to tenant schema
            // This ensures all queries run in the correct schema
            var setSchemaCommand = $"SET search_path TO {schemaName}, public;";
            
            // Prepend schema setting to the command
            command.CommandText = $"{setSchemaCommand}\n{command.CommandText}";
        }
    }
}

/// <summary>
/// Interface for accessing current tenant context.
/// Implementation will be provided by Engine layer.
/// </summary>
public interface ITenantContextAccessor
{
    /// <summary>
    /// Gets the current tenant schema name
    /// </summary>
    string? GetCurrentSchema();

    /// <summary>
    /// Gets the current tenant ID
    /// </summary>
    Guid? GetCurrentTenantId();
}

