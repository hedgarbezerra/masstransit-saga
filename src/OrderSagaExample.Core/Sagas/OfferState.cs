using MassTransit;

namespace OrderSagaExample.Core.Sagas;

public class OfferState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; }
    public string OfferId { get; set; }
    public decimal DiscountPercentage { get; set; }
    public DateTime ValidUntil { get; set; }
    public List<string> ApplicableProductIds { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
