namespace SagaPattern.Orders.Common.Commands;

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