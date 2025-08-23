namespace OrderSagaExample.Common.Events;

public record OrderSubmitted
{
    public OrderSubmitted() { }
    
    public OrderSubmitted(Guid correlationId, int orderId, int customerId, decimal amount, List<int> productIds)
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

public record InventoryReserved
{
    public InventoryReserved() { }
    
    public InventoryReserved(Guid correlationId, List<int> productIds)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
    }
    
    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
}

public record InventoryReservationFailed
{
    public InventoryReservationFailed() { }
    
    public InventoryReservationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }
    
    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public record PaymentProcessed
{
    public PaymentProcessed() { }
    
    public PaymentProcessed(Guid correlationId, string transactionId)
    {
        CorrelationId = correlationId;
        TransactionId = transactionId;
    }
    
    public Guid CorrelationId { get; init; }
    public string TransactionId { get; init; } = string.Empty;
}

public record PaymentFailed
{
    public PaymentFailed() { }
    
    public PaymentFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }
    
    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public record OrderCreated
{
    public OrderCreated() { }
    
    public OrderCreated(Guid correlationId, int orderId)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
    }
    
    public Guid CorrelationId { get; init; }
    public int OrderId { get; init; }
}

public record OrderCreationFailed
{
    public OrderCreationFailed() { }
    
    public OrderCreationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }
    
    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public record OrderCompleted
{
    public OrderCompleted() { }
    
    public OrderCompleted(Guid correlationId)
    {
        CorrelationId = correlationId;
    }
    
    public Guid CorrelationId { get; init; }
}

public record OrderFailed
{
    public OrderFailed() { }
    
    public OrderFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }
    
    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

// Eventos de compensação
public record InventoryCompensationCompleted
{
    public InventoryCompensationCompleted() { }
    
    public InventoryCompensationCompleted(Guid correlationId, List<int> productIds)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
    }
    
    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
}

public record InventoryCompensationFailed
{
    public InventoryCompensationFailed() { }
    
    public InventoryCompensationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }
    
    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public record PaymentCompensationCompleted
{
    public PaymentCompensationCompleted() { }
    
    public PaymentCompensationCompleted(Guid correlationId, string transactionId, int customerId, decimal amount)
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

public record PaymentCompensationFailed
{
    public PaymentCompensationFailed() { }
    
    public PaymentCompensationFailed(Guid correlationId, string transactionId, string reason)
    {
        CorrelationId = correlationId;
        TransactionId = transactionId;
        Reason = reason;
    }
    
    public Guid CorrelationId { get; init; }
    public string TransactionId { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}
