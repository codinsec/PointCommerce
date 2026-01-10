namespace PointCommerce.Infrastructure.Logging;

/// <summary>
/// Interface for structured logging service.
/// Abstraction over Serilog or other logging frameworks.
/// </summary>
public interface ILoggerService
{
    /// <summary>
    /// Logs a debug message
    /// </summary>
    void LogDebug(string message, params object[] args);

    /// <summary>
    /// Logs an information message
    /// </summary>
    void LogInformation(string message, params object[] args);

    /// <summary>
    /// Logs a warning message
    /// </summary>
    void LogWarning(string message, params object[] args);

    /// <summary>
    /// Logs an error message
    /// </summary>
    void LogError(Exception exception, string message, params object[] args);

    /// <summary>
    /// Logs a critical error
    /// </summary>
    void LogCritical(Exception exception, string message, params object[] args);

    /// <summary>
    /// Logs with structured properties
    /// </summary>
    void LogWithProperties(
        string level, 
        string message, 
        Dictionary<string, object> properties);
}

