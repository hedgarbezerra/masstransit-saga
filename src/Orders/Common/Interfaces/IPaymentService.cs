namespace SagaPattern.Orders.Common.Interfaces;

public interface IPaymentService
{
    Task<PaymentResult> ProcessPaymentAsync(int customerId, decimal amount, CancellationToken cancellationToken);
    Task RefundPaymentAsync(int customerId, decimal amount, CancellationToken cancellationToken);
    Task RefundPaymentAsync(string transactionId, decimal amount);
}

public class PaymentResult
{
    public bool IsSuccess { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}