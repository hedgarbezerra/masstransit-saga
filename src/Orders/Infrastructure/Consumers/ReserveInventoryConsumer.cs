using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Commands;
using SagaPattern.Orders.Common.Events;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Orders.Infrastructure.Consumers;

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

            var success =
                await _inventoryService.ReserveItemsAsync(context.Message.ProductIds, context.CancellationToken);

            if (success)
            {
                _sagaLogger.LogSagaEvent("Order", correlationId, nameof(EventInventoryReserved),
                    new { context.Message.ProductIds });

                await context.Publish(new EventInventoryReserved(correlationId, context.Message.ProductIds,
                    DateTime.UtcNow));

                _logger.LogInformation(
                    "Inventário reservado com sucesso para produtos {ProductIds}. CorrelationId: {CorrelationId}",
                    string.Join(", ", context.Message.ProductIds), correlationId);
            }
            else
            {
                _sagaLogger.LogSagaError("Order", correlationId,
                    "Falha na reserva de inventário - EventInventoryReservationFailed");

                await context.Publish(new EventInventoryReservationFailed(correlationId, context.Message.ProductIds,
                    "Estoque insuficiente"));

                _logger.LogWarning(
                    "Falha na reserva de inventário para produtos {ProductIds}. CorrelationId: {CorrelationId}",
                    string.Join(", ", context.Message.ProductIds), correlationId);
            }
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("Order", correlationId, "Erro na reserva de inventário", ex);
            _logger.LogError(ex,
                "Erro ao reservar inventário para produtos {ProductIds}, CorrelationId: {CorrelationId}",
                string.Join(", ", context.Message.ProductIds), correlationId);

            await context.Publish(
                new EventInventoryReservationFailed(correlationId, context.Message.ProductIds, ex.Message));
        }
    }
}