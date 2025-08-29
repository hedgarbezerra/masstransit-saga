namespace SagaPattern.Orders.Common.Events;

public record EventPaymentProcessed
{
    public EventPaymentProcessed()
    {
    }

    public EventPaymentProcessed(Guid correlationId, int customerId, decimal amount, string transactionId)
    {
        CorrelationId = correlationId;
        CustomerId = customerId;
        Amount = amount;
        TransactionId = transactionId;
    }

    public Guid CorrelationId { get; init; }
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
    public string TransactionId { get; init; } = string.Empty;
}

public record EventPaymentFailed
{
    public EventPaymentFailed()
    {
    }

    public EventPaymentFailed(Guid correlationId, int customerId, decimal amount, string reason)
    {
        CorrelationId = correlationId;
        CustomerId = customerId;
        Amount = amount;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public record EventPaymentRefunded
{
    public EventPaymentRefunded()
    {
    }

    public EventPaymentRefunded(Guid correlationId, int customerId, decimal amount, DateTime refundDate)
    {
        CorrelationId = correlationId;
        CustomerId = customerId;
        Amount = amount;
        RefundDate = refundDate;
    }

    public Guid CorrelationId { get; init; }
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
    public DateTime RefundDate { get; init; }
}

public record EventPaymentRefundedByTransaction
{
    public EventPaymentRefundedByTransaction()
    {
    }

    public EventPaymentRefundedByTransaction(Guid correlationId, string transactionId, decimal amount,
        DateTime refundDate)
    {
        CorrelationId = correlationId;
        TransactionId = transactionId;
        Amount = amount;
        RefundDate = refundDate;
    }

    public Guid CorrelationId { get; init; }
    public string TransactionId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime RefundDate { get; init; }
}

// Eventos de compensação de Payment
public record EventPaymentCompensationCompleted
{
    public EventPaymentCompensationCompleted()
    {
    }

    public EventPaymentCompensationCompleted(Guid correlationId, string transactionId, int customerId, decimal amount)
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

public record EventPaymentCompensationFailed
{
    public EventPaymentCompensationFailed()
    {
    }

    public EventPaymentCompensationFailed(Guid correlationId, string transactionId, string reason)
    {
        CorrelationId = correlationId;
        TransactionId = transactionId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string TransactionId { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}