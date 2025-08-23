using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Users;

public class UserCreationFailedConsumer : IConsumer<UserCreationFailed>
{
    private readonly ILogger<UserCreationFailedConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public UserCreationFailedConsumer(ILogger<UserCreationFailedConsumer> logger, ISagaLogger sagaLogger)
    {
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<UserCreationFailed> context)
    {
        var correlationId = context.Message.CorrelationId;

        try
        {
            _sagaLogger.LogSagaEvent(nameof(UserCreationFailed), correlationId, nameof(UserCreationFailed), context.Message);

            _logger.LogWarning("Falha na criação do usuário para {Email} com correlação {CorrelationId}. Motivo: {Reason}",
                context.Message.Email, correlationId, context.Message.Reason);

            // Aqui você pode adicionar lógica adicional para tratar falhas de criação de usuário
            // Por exemplo: notificar administradores, registrar em sistema de monitoramento, etc.
            
            _logger.LogInformation("Processamento de falha na criação do usuário concluído para correlação {CorrelationId}",
                correlationId);
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserCreationFailed", correlationId, "Erro ao processar falha na criação do usuário", ex);
            _logger.LogError(ex, "Erro ao processar falha na criação do usuário para correlação {CorrelationId}", correlationId);
            throw;
        }
    }
}
