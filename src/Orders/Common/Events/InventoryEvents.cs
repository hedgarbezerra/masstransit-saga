namespace SagaPattern.Orders.Common.Events;

public record EventInventoryReserved
{
    public EventInventoryReserved()
    {
    }

    public EventInventoryReserved(Guid correlationId, List<int> productIds, DateTime reservationDate)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
        ReservationDate = reservationDate;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
    public DateTime ReservationDate { get; init; }
}

public record EventInventoryReservationFailed
{
    public EventInventoryReservationFailed()
    {
    }

    public EventInventoryReservationFailed(Guid correlationId, List<int> productIds, string reason)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
    public string Reason { get; init; } = string.Empty;
}

public record EventInventoryReservationReleased
{
    public EventInventoryReservationReleased()
    {
    }

    public EventInventoryReservationReleased(Guid correlationId, List<int> productIds, DateTime releaseDate)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
        ReleaseDate = releaseDate;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
    public DateTime ReleaseDate { get; init; }
}

public record EventInventoryReleased
{
    public EventInventoryReleased()
    {
    }

    public EventInventoryReleased(Guid correlationId, List<int> productIds, DateTime releaseDate)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
        ReleaseDate = releaseDate;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
    public DateTime ReleaseDate { get; init; }
}

public record EventInventoryAvailabilityChecked
{
    public EventInventoryAvailabilityChecked()
    {
    }

    public EventInventoryAvailabilityChecked(Guid correlationId, List<int> productIds, bool isAvailable)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
        IsAvailable = isAvailable;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
    public bool IsAvailable { get; init; }
}

// Eventos de compensação de Inventory
public record EventInventoryCompensationCompleted
{
    public EventInventoryCompensationCompleted()
    {
    }

    public EventInventoryCompensationCompleted(Guid correlationId, List<int> productIds)
    {
        CorrelationId = correlationId;
        ProductIds = productIds;
    }

    public Guid CorrelationId { get; init; }
    public List<int> ProductIds { get; init; } = [];
}

public record EventInventoryCompensationFailed
{
    public EventInventoryCompensationFailed()
    {
    }

    public EventInventoryCompensationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}