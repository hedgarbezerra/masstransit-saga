namespace SagaPattern.Orders.Common.Commands;

public record ProcessPayment
{
    public ProcessPayment()
    {
    }

    public ProcessPayment(Guid correlationId, int customerId, decimal amount)
    {
        CorrelationId = correlationId;
        CustomerId = customerId;
        Amount = amount;
    }

    public Guid CorrelationId { get; init; }
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
}