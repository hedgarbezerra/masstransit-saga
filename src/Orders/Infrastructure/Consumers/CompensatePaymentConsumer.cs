using MassTransit;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Commands;
using SagaPattern.Orders.Common.Events;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Orders.Infrastructure.Consumers;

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
            "OrderSaga",
            message.CorrelationId,
            "CompensatePayment",
            message,
            $"Iniciando compensação de pagamento para transação: {message.TransactionId}, Cliente: {message.CustomerId}, Valor: {message.Amount:C}"
        );

        try
        {
            // Simular compensação de pagamento (estorno)
            await _paymentService.RefundPaymentAsync(message.TransactionId, message.Amount);

            _sagaLogger.LogSagaEvent(
                "OrderSaga",
                message.CorrelationId,
                nameof(EventPaymentCompensationCompleted),
                message,
                $"Compensação de pagamento concluída com sucesso para transação: {message.TransactionId}"
            );

            // Publicar evento de compensação concluída
            await context.Publish(new EventPaymentCompensationCompleted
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
                "OrderSaga",
                message.CorrelationId,
                $"Erro na compensação de pagamento: {ex.Message}",
                ex
            );

            // Publicar evento de falha na compensação
            await context.Publish(new EventPaymentCompensationFailed
            {
                CorrelationId = message.CorrelationId,
                TransactionId = message.TransactionId,
                Reason = ex.Message
            });
        }
    }
}