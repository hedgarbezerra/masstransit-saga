using MassTransit;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Commands;
using SagaPattern.Orders.Common.Events;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Orders.Infrastructure.Consumers;

public class CompensateInventoryConsumer : IConsumer<CompensateInventory>
{
    private readonly IInventoryService _inventoryService;
    private readonly ISagaLogger _sagaLogger;

    public CompensateInventoryConsumer(IInventoryService inventoryService, ISagaLogger sagaLogger)
    {
        _inventoryService = inventoryService;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<CompensateInventory> context)
    {
        var message = context.Message;

        _sagaLogger.LogSagaEvent(
            "OrderSaga",
            message.CorrelationId,
            nameof(CompensateInventory),
            message,
            $"Iniciando compensação de inventário para produtos: {string.Join(", ", message.ProductIds)}"
        );

        try
        {
            // Simular compensação de inventário (liberar produtos reservados)
            await _inventoryService.ReleaseInventoryAsync(message.ProductIds);

            _sagaLogger.LogSagaEvent(
                "OrderSaga",
                message.CorrelationId,
                nameof(EventInventoryCompensationCompleted),
                message,
                $"Compensação de inventário concluída com sucesso para produtos: {string.Join(", ", message.ProductIds)}"
            );

            // Publicar evento de compensação concluída
            await context.Publish(new EventInventoryCompensationCompleted
            {
                CorrelationId = message.CorrelationId,
                ProductIds = message.ProductIds
            });
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError(
                "OrderSaga",
                message.CorrelationId,
                $"Erro na compensação de inventário: {ex.Message}",
                ex
            );

            // Publicar evento de falha na compensação
            await context.Publish(new EventInventoryCompensationFailed
            {
                CorrelationId = message.CorrelationId,
                Reason = ex.Message
            });
        }
    }
}