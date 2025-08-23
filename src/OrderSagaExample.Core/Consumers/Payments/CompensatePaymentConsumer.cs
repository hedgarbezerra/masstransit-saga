using MassTransit;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Payments;

public class CompensatePaymentConsumer : IConsumer<CompensatePayment>
{
    private readonly IPaymentService _paymentService;
    private readonly ISagaLogger _sagaLogger;

    public CompensatePaymentConsumer(IPaymentService paymentService, ISagaLogger sagaLogger)
    {
        _paymentService = paymentService;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<CompensatePayment> context)
    {
        var message = context.Message;
        
        _sagaLogger.LogSagaEvent(
            sagaType: "OrderSaga",
            correlationId: message.CorrelationId,
            eventName: "CompensatePayment",
            eventData: message,
            message: $"Iniciando compensação de pagamento para transação: {message.TransactionId}, Cliente: {message.CustomerId}, Valor: {message.Amount:C}"
        );

        try
        {
            // Simular compensação de pagamento (estorno)
            await _paymentService.RefundPaymentAsync(message.TransactionId, message.Amount);
            
            _sagaLogger.LogSagaEvent(
                sagaType: "OrderSaga",
                correlationId: message.CorrelationId,
                eventName: nameof(PaymentCompensationCompleted),
                eventData: message,
                message: $"Compensação de pagamento concluída com sucesso para transação: {message.TransactionId}"
            );

            // Publicar evento de compensação concluída
            await context.Publish(new PaymentCompensationCompleted
            {
                CorrelationId = message.CorrelationId,
                TransactionId = message.TransactionId,
                CustomerId = message.CustomerId,
                Amount = message.Amount
            });
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError(
                sagaType: "OrderSaga",
                correlationId: message.CorrelationId,
                error: $"Erro na compensação de pagamento: {ex.Message}",
                exception: ex
            );

            // Publicar evento de falha na compensação
            await context.Publish(new PaymentCompensationFailed
            {
                CorrelationId = message.CorrelationId,
                TransactionId = message.TransactionId,
                Reason = ex.Message
            });
        }
    }
}

// Usar eventos centralizados de OrderEvents.cs
