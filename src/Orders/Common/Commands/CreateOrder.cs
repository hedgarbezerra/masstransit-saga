namespace SagaPattern.Orders.Common.Commands;

public record CreateOrder
{
    public CreateOrder()
    {
    }

    public CreateOrder(Guid correlationId, int orderId, int customerId, decimal amount, List<int> productIds)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        ProductIds = productIds;
    }

    public Guid CorrelationId { get; init; }
    public int OrderId { get; init; }
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
    public List<int> ProductIds { get; init; } = [];
}