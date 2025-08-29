namespace SagaPattern.Orders.Common.Interfaces;

public interface IOrderService
{
    Task<bool> CreateOrderAsync(int orderId, int customerId, decimal amount, List<int> productIds,
        CancellationToken cancellationToken);

    Task CancelOrderAsync(int orderId, CancellationToken cancellationToken);
}