namespace OrderSagaExample.Common.DTOs.Orders;

public class OrderRequest
{
    public OrderRequest() { }
    
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public List<OrderItemRequest> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public PaymentInfoRequest PaymentInfo { get; set; } = new();
}

public class OrderItemRequest
{
    public OrderItemRequest() { }
    
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PaymentInfoRequest
{
    public PaymentInfoRequest() { }
    
    public string CardNumber { get; set; } = string.Empty;
    public string CardHolderName { get; set; } = string.Empty;
    public string ExpirationDate { get; set; } = string.Empty;
    public string CVV { get; set; } = string.Empty;
}
