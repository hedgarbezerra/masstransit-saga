namespace OrderSagaExample.Common.DTOs.Orders;

public class OrderResponse
{
    public OrderResponse() { }
    
    public Guid OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class OrderStatusResponse
{
    public OrderStatusResponse() { }
    
    public Guid OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
    public List<string> ProcessingSteps { get; set; } = [];
}