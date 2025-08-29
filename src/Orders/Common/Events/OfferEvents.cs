namespace SagaPattern.Orders.Common.Events;

public record OfferCreated
{
    public OfferCreated()
    {
    }

    public OfferCreated(Guid correlationId, string offerId, decimal discountPercentage, DateTime validUntil,
        List<string> applicableProductIds)
    {
        CorrelationId = correlationId;
        OfferId = offerId;
        DiscountPercentage = discountPercentage;
        ValidUntil = validUntil;
        ApplicableProductIds = applicableProductIds;
    }

    public Guid CorrelationId { get; init; }
    public string OfferId { get; init; } = string.Empty;
    public decimal DiscountPercentage { get; init; }
    public DateTime ValidUntil { get; init; }
    public List<string> ApplicableProductIds { get; init; } = [];
}

public record OfferActivated
{
    public OfferActivated()
    {
    }

    public OfferActivated(Guid correlationId)
    {
        CorrelationId = correlationId;
    }

    public Guid CorrelationId { get; init; }
}

public record OfferExpired
{
    public OfferExpired()
    {
    }

    public OfferExpired(Guid correlationId)
    {
        CorrelationId = correlationId;
    }

    public Guid CorrelationId { get; init; }
}

public record OfferAppliedToOrder
{
    public OfferAppliedToOrder()
    {
    }

    public OfferAppliedToOrder(Guid correlationId, string orderId, decimal discountAmount)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        DiscountAmount = discountAmount;
    }

    public Guid CorrelationId { get; init; }
    public string OrderId { get; init; } = string.Empty;
    public decimal DiscountAmount { get; init; }
}

// Eventos específicos para ofertas de boas-vindas
public record WelcomeOfferCreated
{
    public WelcomeOfferCreated()
    {
    }

    public WelcomeOfferCreated(Guid correlationId, Guid offerId, decimal discountPercentage)
    {
        CorrelationId = correlationId;
        OfferId = offerId;
        DiscountPercentage = discountPercentage;
    }

    public Guid CorrelationId { get; init; }
    public Guid OfferId { get; init; }
    public decimal DiscountPercentage { get; init; }
}

public record WelcomeOfferCreationFailed
{
    public WelcomeOfferCreationFailed()
    {
    }

    public WelcomeOfferCreationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Reason { get; init; }
}