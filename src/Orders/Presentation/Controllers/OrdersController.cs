using Microsoft.AspNetCore.Mvc;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Commands;

namespace SagaPattern.Orders.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IInventoryService _inventoryService;
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;

    public OrdersController(
        IOrderService orderService,
        IPaymentService paymentService,
        IInventoryService inventoryService)
    {
        _orderService = orderService;
        _paymentService = paymentService;
        _inventoryService = inventoryService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrder command)
    {
        try
        {
            var result = await _orderService.CreateOrderAsync(command.OrderId, command.CustomerId, command.Amount,
                command.ProductIds, CancellationToken.None);

            if (result) return Ok(new { message = "Pedido criado com sucesso", orderId = command.OrderId });

            return BadRequest(new { message = "Falha ao criar pedido" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("reserve-inventory")]
    public async Task<IActionResult> ReserveInventory([FromBody] ReserveInventory command)
    {
        try
        {
            var result = await _inventoryService.ReserveItemsAsync(command.ProductIds, CancellationToken.None);

            if (result) return Ok(new { message = "Estoque reservado com sucesso" });

            return BadRequest(new { message = "Falha ao reservar estoque" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("process-payment")]
    public async Task<IActionResult> ProcessPayment([FromBody] ProcessPayment command)
    {
        try
        {
            var result =
                await _paymentService.ProcessPaymentAsync(command.CustomerId, command.Amount, CancellationToken.None);

            if (result.IsSuccess)
                return Ok(new { message = "Pagamento processado com sucesso", transactionId = result.TransactionId });

            return BadRequest(new { message = "Falha ao processar pagamento" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("compensate-inventory")]
    public async Task<IActionResult> CompensateInventory([FromBody] CompensateInventory command)
    {
        try
        {
            await _inventoryService.ReleaseInventoryAsync(command.ProductIds);
            var result = true;

            if (result) return Ok(new { message = "Compensação de estoque realizada com sucesso" });

            return BadRequest(new { message = "Falha ao compensar estoque" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("compensate-payment")]
    public async Task<IActionResult> CompensatePayment([FromBody] CompensatePayment command)
    {
        try
        {
            await _paymentService.RefundPaymentAsync(command.TransactionId, command.Amount);
            var result = true;

            if (result)
                return Ok(new
                {
                    message = "Compensação de pagamento realizada com sucesso", transactionId = command.TransactionId
                });

            return BadRequest(new { message = "Falha ao compensar pagamento" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }
}