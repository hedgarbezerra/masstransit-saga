using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Commands;
using SagaPattern.Orders.Common.Events;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Orders.Infrastructure.Consumers;

public class ProcessPaymentConsumer : IConsumer<ProcessPayment>
{
    private readonly ILogger<ProcessPaymentConsumer> _logger;
    private readonly IPaymentService _paymentService;
    private readonly ISagaLogger _sagaLogger;

    public ProcessPaymentConsumer(
        IPaymentService paymentService,
        ILogger<ProcessPaymentConsumer> logger,
        ISagaLogger sagaLogger)
    {
        _paymentService = paymentService;
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<ProcessPayment> context)
    {
        var correlationId = context.Message.CorrelationId;

        try
        {
            _sagaLogger.LogSagaEvent("Order", correlationId, nameof(ProcessPayment), context.Message);

            _logger.LogInformation(
                "Processando pagamento para cliente {CustomerId}, valor {Amount} com correlação {CorrelationId}",
                context.Message.CustomerId, context.Message.Amount, correlationId);

            var result = await _paymentService.ProcessPaymentAsync(
                context.Message.CustomerId,
                context.Message.Amount,
                context.CancellationToken);

            if (result.IsSuccess)
            {
                _sagaLogger.LogSagaEvent("Order", correlationId, nameof(EventPaymentProcessed),
                    new { result.TransactionId, context.Message.Amount });

                await context.Publish(new EventPaymentProcessed(correlationId, context.Message.CustomerId,
                    context.Message.Amount, result.TransactionId));

                _logger.LogInformation(
                    "Pagamento processado com sucesso. TransactionId: {TransactionId}, CorrelationId: {CorrelationId}",
                    result.TransactionId, correlationId);
            }
            else
            {
                _sagaLogger.LogSagaError("Order", correlationId,
                    $"Falha no pagamento - EventPaymentFailed: {result.ErrorMessage}");

                await context.Publish(new EventPaymentFailed(correlationId, context.Message.CustomerId,
                    context.Message.Amount, result.ErrorMessage ?? "Falha no pagamento"));

                _logger.LogWarning(
                    "Falha no processamento do pagamento. Error: {Error}, CorrelationId: {CorrelationId}",
                    result.ErrorMessage, correlationId);
            }
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("Order", correlationId, "Erro no processamento do pagamento", ex);
            _logger.LogError(ex,
                "Erro ao processar pagamento para cliente {CustomerId}, CorrelationId: {CorrelationId}",
                context.Message.CustomerId, correlationId);

            await context.Publish(new EventPaymentFailed(correlationId, context.Message.CustomerId,
                context.Message.Amount, ex.Message));
        }
    }
}