namespace OrderSagaExample.Core.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string email, string userName);
}

public interface IInventoryService
{
    Task<bool> ReserveInventoryAsync(List<int> productIds);
    Task ReleaseInventoryAsync(List<int> productIds);
}

public interface IOrderService
{
    Task<int> CreateOrderAsync(int customerId, decimal amount, List<int> productIds);
    Task<bool> CancelOrderAsync(int orderId);
}

public interface IPaymentService
{
    Task<string> ProcessPaymentAsync(int customerId, decimal amount);
    Task<bool> RefundPaymentAsync(string transactionId, int customerId, decimal amount);
}
