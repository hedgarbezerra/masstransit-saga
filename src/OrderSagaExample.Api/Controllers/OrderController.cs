using MassTransit;
using Microsoft.AspNetCore.Mvc;
using OrderSagaExample.Common.DTOs.Orders;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;

namespace OrderSagaExample.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IBus _bus;
    private readonly ILogger<OrderController> _logger;

    public OrderController(IBus bus, ILogger<OrderController> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitOrder([FromBody] SubmitOrderRequest request)
    {
        try
        {
            var correlationId = Guid.NewGuid();
            
            _logger.LogInformation("Submetendo pedido {OrderId} com correlação {CorrelationId}", 
                request.OrderId, correlationId);
            
            await _bus.Publish(new OrderSubmitted(
                correlationId,
                request.OrderId,
                request.CustomerId,
                request.Amount,
                request.ProductIds
            ));
            
            return Ok(new { CorrelationId = correlationId, Message = "Pedido submetido para processamento" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao submeter pedido");
            return StatusCode(500, new { Error = "Erro interno do servidor" });
        }
    }

    [HttpGet("status/{correlationId}")]
    public async Task<IActionResult> GetOrderStatus(Guid correlationId)
    {
        // TODO: Implementar consulta de status da saga
        return Ok(new { CorrelationId = correlationId, Status = "Em processamento" });
    }
}

public record SubmitOrderRequest
{
    public SubmitOrderRequest() { }
    
    public SubmitOrderRequest(int orderId, int customerId, decimal amount, List<int> productIds)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        ProductIds = productIds;
    }
    
    public int OrderId { get; init; }
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
    public List<int> ProductIds { get; init; } = [];
}