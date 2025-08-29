using MassTransit;

namespace SagaPattern.Orders.Infrastructure.Sagas;

// Estado da saga
public class OrderState : SagaStateMachineInstance
{
    public string CurrentState { get; set; } = null!;
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public List<int> ProductIds { get; set; } = new();
    public string? PaymentTransactionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
    public Guid CorrelationId { get; set; }
}