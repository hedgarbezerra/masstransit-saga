using Microsoft.Extensions.Logging;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Shared.Infrastructure.MassTransit;

public class SagaLogger : ISagaLogger
{
    private readonly ILogger<SagaLogger> _logger;

    public SagaLogger(ILogger<SagaLogger> logger)
    {
        _logger = logger;
    }

    public void LogSagaEvent<TEvent>(string sagaType, Guid correlationId, string eventName, TEvent? eventData = default,
        string? message = null)
    {
        _logger.LogInformation(
            "Saga Event: {SagaType} | CorrelationId: {CorrelationId} | Event: {EventName} | Message: {Message}",
            sagaType, correlationId, eventName, message ?? "No message");
    }

    public void LogSagaStateChange(string sagaType, Guid correlationId, string fromState, string toState,
        string? reason = null)
    {
        _logger.LogInformation(
            "Saga State Change: {SagaType} | CorrelationId: {CorrelationId} | From: {FromState} | To: {ToState} | Reason: {Reason}",
            sagaType, correlationId, fromState, toState, reason ?? "No reason");
    }

    public void LogSagaCommand<TCommand>(string sagaType, Guid correlationId, string commandName,
        TCommand? commandData = default)
    {
        _logger.LogInformation(
            "Saga Command: {SagaType} | CorrelationId: {CorrelationId} | Command: {CommandName}",
            sagaType, correlationId, commandName);
    }

    public void LogSagaError(string sagaType, Guid correlationId, string error, Exception? exception = null)
    {
        if (exception != null)
            _logger.LogError(exception,
                "Saga Error: {SagaType} | CorrelationId: {CorrelationId} | Error: {Error}",
                sagaType, correlationId, error);
        else
            _logger.LogError(
                "Saga Error: {SagaType} | CorrelationId: {CorrelationId} | Error: {Error}",
                sagaType, correlationId, error);
    }

    public void LogSagaCompensation(string sagaType, Guid correlationId, string compensationAction,
        string? reason = null)
    {
        _logger.LogWarning(
            "Saga Compensation: {SagaType} | CorrelationId: {CorrelationId} | Action: {CompensationAction} | Reason: {Reason}",
            sagaType, correlationId, compensationAction, reason ?? "No reason");
    }
}