using Microsoft.Extensions.Logging;
using OrderSagaExample.Common;

namespace OrderSagaExample.Core.Implementations;

public class OrderService : IOrderService
{
    private readonly ILogger<OrderService> _logger;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> CreateOrderAsync(int orderId, int customerId, decimal amount, List<int> productIds, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando pedido {OrderId} para cliente {CustomerId}, valor: {Amount:C}", 
            orderId, customerId, amount);
        
        // Simular criação do pedido
        await Task.Delay(800, cancellationToken);
        
        // Simular falha se orderId for 13 (número azarado)
        if (orderId == 13)
        {
            _logger.LogWarning("Falha ao criar pedido {OrderId} - número azarado", orderId);
            return false;
        }
        
        _logger.LogInformation("Pedido {OrderId} criado com sucesso", orderId);
        return true;
    }

    public async Task CancelOrderAsync(int orderId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Cancelando pedido {OrderId}", orderId);
        
        // Simular cancelamento
        await Task.Delay(300, cancellationToken);
        
        _logger.LogInformation("Pedido {OrderId} cancelado com sucesso", orderId);
    }
}