using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Orders;

public class ReserveInventoryConsumer : IConsumer<ReserveInventory>
{
    private readonly IInventoryService _inventoryService;
    private readonly ILogger<ReserveInventoryConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public ReserveInventoryConsumer(
        IInventoryService inventoryService, 
        ILogger<ReserveInventoryConsumer> logger,
        ISagaLogger sagaLogger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<ReserveInventory> context)
    {
        var correlationId = context.Message.CorrelationId;
        
        try
        {
            _sagaLogger.LogSagaEvent("Order", correlationId, nameof(ReserveInventory), context.Message);
            
            _logger.LogInformation("Reservando inventário para produtos {ProductIds} com correlação {CorrelationId}", 
                string.Join(", ", context.Message.ProductIds), correlationId);

            var success = await _inventoryService.ReserveItemsAsync(context.Message.ProductIds, context.CancellationToken);
            
            if (success)
            {
                _sagaLogger.LogSagaEvent("Order", correlationId, nameof(InventoryReserved), new { ProductIds = context.Message.ProductIds });
                
                await context.Publish(new InventoryReserved(correlationId, context.Message.ProductIds));
                
                _logger.LogInformation("Inventário reservado com sucesso para produtos {ProductIds}. CorrelationId: {CorrelationId}", 
                    string.Join(", ", context.Message.ProductIds), correlationId);
            }
            else
            {
                _sagaLogger.LogSagaError("Order", correlationId, "Falha na reserva de inventário - InventoryReservationFailed");
                
                await context.Publish(new InventoryReservationFailed(correlationId, "Estoque insuficiente"));
                
                _logger.LogWarning("Falha na reserva de inventário para produtos {ProductIds}. CorrelationId: {CorrelationId}", 
                    string.Join(", ", context.Message.ProductIds), correlationId);
            }
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("Order", correlationId, "Erro na reserva de inventário", ex);
            _logger.LogError(ex, "Erro ao reservar inventário para produtos {ProductIds}, CorrelationId: {CorrelationId}", 
                string.Join(", ", context.Message.ProductIds), correlationId);
            
            await context.Publish(new InventoryReservationFailed(correlationId, ex.Message));
        }
    }
}
