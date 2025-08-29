namespace SagaPattern.Orders.Common.DTOs;

public record OrderConfirmationEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string OrderId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public DateTime OrderDate { get; init; }
    public List<OrderItemEmailInfoDto> Items { get; init; } = [];
}

public record OrderCancellationEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string OrderId { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public DateTime CancellationDate { get; init; }
}

public record OrderStatusUpdateEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string OrderId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public DateTime UpdateDate { get; init; }
    public string? AdditionalInfo { get; init; }
}

public record OrderItemEmailInfoDto
{
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal TotalPrice { get; init; }
}