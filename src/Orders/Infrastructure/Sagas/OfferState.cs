using MassTransit;

namespace SagaPattern.Orders.Infrastructure.Sagas;

public class OfferState : SagaStateMachineInstance
{
    public string CurrentState { get; set; } = string.Empty;
    public string OfferId { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public DateTime ValidUntil { get; set; }
    public List<string> ApplicableProductIds { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid CorrelationId { get; set; }
}