using MassTransit;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Orders;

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
            sagaType: "OrderSaga",
            correlationId: message.CorrelationId,
            eventName: nameof(CompensateInventory),
            eventData: message,
            message: $"Iniciando compensação de inventário para produtos: {string.Join(", ", message.ProductIds)}"
        );

        try
        {
            // Simular compensação de inventário (liberar produtos reservados)
            await _inventoryService.ReleaseInventoryAsync(message.ProductIds);
            
            _sagaLogger.LogSagaEvent(
                sagaType: "OrderSaga",
                correlationId: message.CorrelationId,
                eventName: nameof(InventoryCompensationCompleted),
                eventData: message,
                message: $"Compensação de inventário concluída com sucesso para produtos: {string.Join(", ", message.ProductIds)}"
            );

            // Publicar evento de compensação concluída
            await context.Publish(new InventoryCompensationCompleted
            {
                CorrelationId = message.CorrelationId,
                ProductIds = message.ProductIds
            });
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError(
                sagaType: "OrderSaga",
                correlationId: message.CorrelationId,
                error: $"Erro na compensação de inventário: {ex.Message}",
                exception: ex
            );

            // Publicar evento de falha na compensação
            await context.Publish(new InventoryCompensationFailed
            {
                CorrelationId = message.CorrelationId,
                Reason = ex.Message
            });
        }
    }
}

// Usar eventos centralizados de OrderEvents.cs
