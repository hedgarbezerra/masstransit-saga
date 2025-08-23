using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Payments;

public class ProcessPaymentConsumer : IConsumer<ProcessPayment>
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<ProcessPaymentConsumer> _logger;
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
            
            _logger.LogInformation("Processando pagamento para cliente {CustomerId}, valor {Amount} com correlação {CorrelationId}", 
                context.Message.CustomerId, context.Message.Amount, correlationId);
            
            var result = await _paymentService.ProcessPaymentAsync(
                context.Message.CustomerId, 
                context.Message.Amount, 
                context.CancellationToken);

            if (result.IsSuccess)
            {
                _sagaLogger.LogSagaEvent("Order", correlationId, nameof(PaymentProcessed), 
                    new { TransactionId = result.TransactionId, Amount = context.Message.Amount });
                
                await context.Publish(new PaymentProcessed(correlationId, result.TransactionId));
                
                _logger.LogInformation("Pagamento processado com sucesso. TransactionId: {TransactionId}, CorrelationId: {CorrelationId}", 
                    result.TransactionId, correlationId);
            }
            else
            {
                _sagaLogger.LogSagaError("Order", correlationId, $"Falha no pagamento - PaymentFailed: {result.ErrorMessage}");
                
                await context.Publish(new PaymentFailed(correlationId, result.ErrorMessage ?? "Falha no pagamento"));
                
                _logger.LogWarning("Falha no processamento do pagamento. Error: {Error}, CorrelationId: {CorrelationId}", 
                    result.ErrorMessage, correlationId);
            }
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("Order", correlationId, "Erro no processamento do pagamento", ex);
            _logger.LogError(ex, "Erro ao processar pagamento para cliente {CustomerId}, CorrelationId: {CorrelationId}", 
                context.Message.CustomerId, correlationId);
            
            await context.Publish(new PaymentFailed(correlationId, ex.Message));
        }
    }
}
