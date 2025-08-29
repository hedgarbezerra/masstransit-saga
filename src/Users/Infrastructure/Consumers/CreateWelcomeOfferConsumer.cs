using MassTransit;
using Microsoft.Extensions.Logging;
using SagaPattern.Shared.Common.Interfaces;
using SagaPattern.Users.Common.Events;

namespace SagaPattern.Users.Infrastructure.Consumers;

public class CreateWelcomeOfferConsumer : IConsumer<EventWelcomeEmailSent>
{
    private readonly ILogger<CreateWelcomeOfferConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public CreateWelcomeOfferConsumer(ILogger<CreateWelcomeOfferConsumer> logger, ISagaLogger sagaLogger)
    {
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<EventWelcomeEmailSent> context)
    {
        var correlationId = context.Message.CorrelationId;

        try
        {
            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "CreateWelcomeOffer", context.Message);

            _logger.LogInformation("Criando oferta de boas-vindas para usuário com correlação {CorrelationId}",
                correlationId);

            // Simular criação da oferta de boas-vindas
            await Task.Delay(500, context.CancellationToken);

            var offerId = Guid.NewGuid();
            var discountPercentage = 10.0m;

            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "EventWelcomeOfferCreated",
                new { OfferId = offerId, DiscountPercentage = discountPercentage });

            await context.Publish(new EventWelcomeOfferCreated(correlationId, offerId, discountPercentage));

            _logger.LogInformation(
                "Oferta de boas-vindas criada com sucesso. OfferId: {OfferId}, CorrelationId: {CorrelationId}",
                offerId, correlationId);
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha na criação da oferta de boas-vindas",
                ex);
            _logger.LogError(ex, "Erro ao criar oferta de boas-vindas para correlação {CorrelationId}", correlationId);

            await context.Publish(new EventWelcomeOfferCreationFailed(correlationId, ex.Message));
        }
    }
}