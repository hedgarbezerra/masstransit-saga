namespace SagaPattern.Orders.Common.Entities;

public class Offer
{
    public string Id { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public bool IsActive { get; set; }
    public string? UserId { get; set; }
    public List<string> ApplicableProductIds { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}