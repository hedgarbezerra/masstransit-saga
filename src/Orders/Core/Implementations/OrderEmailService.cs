using MassTransit;
using Microsoft.Extensions.Logging;
using SagaPattern.Orders.Common.DTOs;
using SagaPattern.Orders.Common.Events;
using SagaPattern.Orders.Common.Interfaces;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Orders.Core.Implementations;

public class OrderEmailService : IOrderEmailService
{
    private readonly IEmailService _emailService;
    private readonly ILogger<OrderEmailService> _logger;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderEmailService(ILogger<OrderEmailService> logger, IPublishEndpoint publishEndpoint,
        IEmailService emailService)
    {
        _logger = logger;
        _publishEndpoint = publishEndpoint;
        _emailService = emailService;
    }

    public async Task<bool> SendOrderConfirmationAsync(OrderConfirmationEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de confirmação de pedido {OrderId} para {Email}", request.OrderId,
            request.Email);

        // Simulação do envio de e-mail
        await _emailService.SendEmailAsync(new EmailRequest
        {
            To = request.Email,
            Subject = "Confirmação de Pedido",
            Body =
                $"Olá {request.CustomerName}, seu pedido {request.OrderId} no valor de {request.Amount:C} foi confirmado."
        }, cancellationToken);

        _logger.LogInformation("E-mail de confirmação de pedido enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de confirmação enviado
        await _publishEndpoint.Publish(new EventOrderConfirmationEmailSent(
                Guid.NewGuid(),
                request.OrderId,
                request.Email,
                request.CustomerName,
                request.Amount,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }

    public async Task<bool> SendOrderCancellationAsync(OrderCancellationEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de cancelamento de pedido {OrderId} para {Email}", request.OrderId,
            request.Email);

        // Simulação do envio de e-mail
        await Task.Delay(800, cancellationToken);

        _logger.LogInformation("E-mail de cancelamento de pedido enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de cancelamento enviado
        await _publishEndpoint.Publish(new EventOrderCancellationEmailSent(
                Guid.NewGuid(),
                request.OrderId,
                request.Email,
                request.CustomerName,
                request.Reason,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }

    public async Task<bool> SendOrderProcessingFailedAsync(string email, string orderId, string failureReason,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de falha no processamento do pedido {OrderId} para {Email}", orderId,
            email);

        // Simulação do envio de e-mail
        await Task.Delay(600, cancellationToken);

        _logger.LogInformation("E-mail de falha no processamento enviado com sucesso para {Email}", email);

        // Publicar evento de e-mail de falha enviado
        await _publishEndpoint.Publish(new EventOrderProcessingFailedEmailSent(
                Guid.NewGuid(),
                orderId,
                email,
                failureReason,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }

    public async Task<bool> SendOrderStatusUpdateAsync(OrderStatusUpdateEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de atualização de status do pedido {OrderId} para {Email}",
            request.OrderId, request.Email);

        // Simulação do envio de email
        await Task.Delay(700, cancellationToken);

        _logger.LogInformation("E-mail de atualização de status enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de atualização enviado
        await _publishEndpoint.Publish(new EventOrderStatusUpdateEmailSent(
                Guid.NewGuid(),
                request.OrderId,
                request.Email,
                request.CustomerName,
                request.Status,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }
}