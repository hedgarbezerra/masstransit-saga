namespace OrderSagaExample.Common.Commands;

public record ReserveInventory
{
    public ReserveInventory()
    {
    }

    public ReserveInventory(Guid correlationId, List<int> productIds)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
}

public record CompensateInventory
{
    public CompensateInventory()
    {
    }

    public CompensateInventory(Guid correlationId, List<int> productIds)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
}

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