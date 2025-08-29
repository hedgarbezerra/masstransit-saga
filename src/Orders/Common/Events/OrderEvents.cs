namespace SagaPattern.Orders.Common.Events;

public record EventOrderSubmitted
{
    public EventOrderSubmitted()
    {
    }

    public EventOrderSubmitted(Guid correlationId, int orderId, int customerId, decimal amount, List<int> productIds)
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

public record EventOrderCreated
{
    public EventOrderCreated()
    {
    }

    public EventOrderCreated(Guid correlationId, int orderId, int customerId, decimal amount, List<int> productIds)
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

public record EventOrderCreationFailed
{
    public EventOrderCreationFailed()
    {
    }

    public EventOrderCreationFailed(Guid correlationId, int orderId, string reason)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public int OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public record EventOrderCancelled
{
    public EventOrderCancelled()
    {
    }

    public EventOrderCancelled(Guid correlationId, int orderId, DateTime cancellationDate)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        CancellationDate = cancellationDate;
    }

    public Guid CorrelationId { get; init; }
    public int OrderId { get; init; }
    public DateTime CancellationDate { get; init; }
}

public record EventOrderCompleted
{
    public EventOrderCompleted()
    {
    }

    public EventOrderCompleted(Guid correlationId)
    {
        CorrelationId = correlationId;
    }

    public Guid CorrelationId { get; init; }
}

public record EventOrderFailed
{
    public EventOrderFailed()
    {
    }

    public EventOrderFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}

// Eventos de e-mail
public record EventOrderConfirmationEmailSent
{
    public EventOrderConfirmationEmailSent()
    {
    }

    public EventOrderConfirmationEmailSent(Guid correlationId, string orderId, string email, string customerName,
        decimal amount, DateTime sentDate)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        Email = email;
        CustomerName = customerName;
        Amount = amount;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string OrderId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime SentDate { get; init; }
}

public record EventOrderCancellationEmailSent
{
    public EventOrderCancellationEmailSent()
    {
    }

    public EventOrderCancellationEmailSent(Guid correlationId, string orderId, string email, string customerName,
        string reason, DateTime sentDate)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        Email = email;
        CustomerName = customerName;
        Reason = reason;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string OrderId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime SentDate { get; init; }
}

public record EventOrderProcessingFailedEmailSent
{
    public EventOrderProcessingFailedEmailSent()
    {
    }

    public EventOrderProcessingFailedEmailSent(Guid correlationId, string orderId, string email, string failureReason,
        DateTime sentDate)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        Email = email;
        FailureReason = failureReason;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string OrderId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FailureReason { get; init; } = string.Empty;
    public DateTime SentDate { get; init; }
}

public record EventOrderStatusUpdateEmailSent
{
    public EventOrderStatusUpdateEmailSent()
    {
    }

    public EventOrderStatusUpdateEmailSent(Guid correlationId, string orderId, string email, string customerName,
        string status, DateTime sentDate)
    {
        CorrelationId = correlationId;
        OrderId = orderId;
        Email = email;
        CustomerName = customerName;
        Status = status;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string OrderId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime SentDate { get; init; }
}