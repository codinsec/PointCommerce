using Microsoft.Extensions.Logging;

namespace PointCommerce.Infrastructure.Logging;

/// <summary>
/// Serilog-based implementation of ILoggerService.
/// </summary>
public class SerilogLoggerService : ILoggerService
{
    private readonly Microsoft.Extensions.Logging.ILogger _logger;

    public SerilogLoggerService(Microsoft.Extensions.Logging.ILogger<SerilogLoggerService> logger)
    {
        _logger = logger;
    }

    public void LogDebug(string message, params object[] args)
    {
        _logger.LogDebug(message, args);
    }

    public void LogInformation(string message, params object[] args)
    {
        _logger.LogInformation(message, args);
    }

    public void LogWarning(string message, params object[] args)
    {
        _logger.LogWarning(message, args);
    }

    public void LogError(Exception exception, string message, params object[] args)
    {
        _logger.LogError(exception, message, args);
    }

    public void LogCritical(Exception exception, string message, params object[] args)
    {
        _logger.LogCritical(exception, message, args);
    }

    public void LogWithProperties(
        string level, 
        string message, 
        Dictionary<string, object> properties)
    {
        var logLevel = level.ToUpperInvariant() switch
        {
            "DEBUG" => LogLevel.Debug,
            "INFORMATION" or "INFO" => LogLevel.Information,
            "WARNING" or "WARN" => LogLevel.Warning,
            "ERROR" => LogLevel.Error,
            "CRITICAL" => LogLevel.Critical,
            _ => LogLevel.Information
        };

        using (_logger.BeginScope(properties))
        {
            _logger.Log(logLevel, message);
        }
    }
}

