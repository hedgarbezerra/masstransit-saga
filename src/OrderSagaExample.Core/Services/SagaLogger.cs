using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace OrderSagaExample.Core.Services;

public class SagaLogger : ISagaLogger
{
    private readonly ILogger<SagaLogger> _logger;

    public SagaLogger(ILogger<SagaLogger> logger)
    {
        _logger = logger;
    }

    public void LogSagaEvent<TEvent>(string sagaType, Guid correlationId, string eventName, TEvent? eventData = default, string? message = null)
    {
        var logMessage = $"SAGA_EVENT | {sagaType} | {correlationId} | {eventName}";
        if (!string.IsNullOrEmpty(message))
            logMessage += $" | {message}";
        
        if (eventData != null)
        {
            var eventJson = JsonSerializer.Serialize(eventData, new JsonSerializerOptions { WriteIndented = false });
            logMessage += $" | Data: {eventJson}";
        }

        _logger.LogInformation(logMessage);
    }

    public void LogSagaStateChange(string sagaType, Guid correlationId, string fromState, string toState, string? reason = null)
    {
        var logMessage = $"SAGA_STATE_CHANGE | {sagaType} | {correlationId} | {fromState} -> {toState}";
        if (!string.IsNullOrEmpty(reason))
            logMessage += $" | Reason: {reason}";

        _logger.LogInformation(logMessage);
    }

    public void LogSagaCommand<TCommand>(string sagaType, Guid correlationId, string commandName, TCommand? commandData = default)
    {
        var logMessage = $"SAGA_COMMAND | {sagaType} | {correlationId} | {commandName}";
        
        if (commandData != null)
        {
            var commandJson = JsonSerializer.Serialize(commandData, new JsonSerializerOptions { WriteIndented = false });
            logMessage += $" | Data: {commandJson}";
        }

        _logger.LogInformation(logMessage);
    }

    public void LogSagaError(string sagaType, Guid correlationId, string error, Exception? exception = null)
    {
        var logMessage = $"SAGA_ERROR | {sagaType} | {correlationId} | {error}";
        
        if (exception != null)
        {
            _logger.LogError(exception, logMessage);
        }
        else
        {
            _logger.LogError(logMessage);
        }
    }

    public void LogSagaCompensation(string sagaType, Guid correlationId, string compensationAction, string? reason = null)
    {
        var logMessage = $"SAGA_COMPENSATION | {sagaType} | {correlationId} | {compensationAction}";
        if (!string.IsNullOrEmpty(reason))
            logMessage += $" | Reason: {reason}";

        _logger.LogWarning(logMessage);
    }
}
