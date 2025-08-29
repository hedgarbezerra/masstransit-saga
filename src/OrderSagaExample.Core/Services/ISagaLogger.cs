namespace OrderSagaExample.Core.Implementations;

public interface ISagaLogger
{
    void LogSagaEvent<TEvent>(string sagaType, Guid correlationId, string eventName, TEvent? eventData = default,
        string? message = null);

    void LogSagaStateChange(string sagaType, Guid correlationId, string fromState, string toState,
        string? reason = null);

    void LogSagaCommand<TCommand>(string sagaType, Guid correlationId, string commandName,
        TCommand? commandData = default);

    void LogSagaError(string sagaType, Guid correlationId, string error, Exception? exception = null);
    void LogSagaCompensation(string sagaType, Guid correlationId, string compensationAction, string? reason = null);
}