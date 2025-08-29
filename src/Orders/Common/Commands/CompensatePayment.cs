namespace SagaPattern.Orders.Common.Commands;

public record CompensatePayment
{
    public CompensatePayment()
    {
    }

    public CompensatePayment(Guid correlationId, string transactionId, int customerId, decimal amount)
    {
        CorrelationId = correlationId;
        TransactionId = transactionId;
        CustomerId = customerId;
        Amount = amount;
    }

    public Guid CorrelationId { get; init; }
    public string TransactionId { get; init; } = string.Empty;
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
}