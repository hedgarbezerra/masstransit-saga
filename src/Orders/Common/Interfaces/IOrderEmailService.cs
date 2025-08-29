using SagaPattern.Orders.Common.DTOs;

namespace SagaPattern.Orders.Common.Interfaces;

public interface IOrderEmailService
{
    /// <summary>
    ///     Envia e-mail de confirmação de pedido
    /// </summary>
    Task<bool> SendOrderConfirmationAsync(OrderConfirmationEmailRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de cancelamento de pedido
    /// </summary>
    Task<bool> SendOrderCancellationAsync(OrderCancellationEmailRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de falha no processamento do pedido
    /// </summary>
    Task<bool> SendOrderProcessingFailedAsync(string email, string orderId, string failureReason,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de atualização de status do pedido
    /// </summary>
    Task<bool> SendOrderStatusUpdateAsync(OrderStatusUpdateEmailRequestDto request,
        CancellationToken cancellationToken = default);
}