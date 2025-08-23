using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Orders;

public class CreateOrderConsumer : IConsumer<CreateOrder>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<CreateOrderConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public CreateOrderConsumer(
        IOrderService orderService, 
        ILogger<CreateOrderConsumer> logger,
        ISagaLogger sagaLogger)
    {
        _orderService = orderService;
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<CreateOrder> context)
    {
        var correlationId = context.Message.CorrelationId;
        
        try
        {
            _sagaLogger.LogSagaEvent("Order", correlationId, nameof(CreateOrder), context.Message);
            
            _logger.LogInformation("Criando pedido {OrderId} para cliente {CustomerId} com correlação {CorrelationId}", 
                context.Message.OrderId, context.Message.CustomerId, correlationId);

            var success = await _orderService.CreateOrderAsync(
                context.Message.OrderId,
                context.Message.CustomerId,
                context.Message.Amount,
                context.Message.ProductIds,
                context.CancellationToken);

            if (success)
            {
                _sagaLogger.LogSagaEvent("Order", correlationId, nameof(OrderCreated), new { OrderId = context.Message.OrderId });
                
                await context.Publish(new OrderCreated(correlationId, context.Message.OrderId));
                
                _logger.LogInformation("Pedido {OrderId} criado com sucesso. CorrelationId: {CorrelationId}", 
                    context.Message.OrderId, correlationId);
            }
            else
            {
                _sagaLogger.LogSagaError("Order", correlationId, "Falha na criação do pedido - OrderCreationFailed");
                
                await context.Publish(new OrderCreationFailed(correlationId, "Falha ao criar pedido"));
                
                _logger.LogWarning("Falha ao criar pedido {OrderId}. CorrelationId: {CorrelationId}", 
                    context.Message.OrderId, correlationId);
            }
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("Order", correlationId, "Erro na criação do pedido", ex);
            _logger.LogError(ex, "Erro ao criar pedido {OrderId} para correlação {CorrelationId}", 
                context.Message.OrderId, correlationId);
            
            await context.Publish(new OrderCreationFailed(correlationId, ex.Message));
        }
    }
}
