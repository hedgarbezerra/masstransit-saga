using MassTransit;
using Microsoft.Extensions.Logging;
using SagaPattern.Users.Common.DTOs;
using SagaPattern.Users.Common.Events;
using SagaPattern.Users.Common.Interfaces;

namespace SagaPattern.Users.Core.Implementations;

public class UserEmailService : IUserEmailService
{
    private readonly ILogger<UserEmailService> _logger;
    private readonly IPublishEndpoint _publishEndpoint;

    public UserEmailService(ILogger<UserEmailService> logger, IPublishEndpoint publishEndpoint)
    {
        _logger = logger;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<bool> SendWelcomeEmailAsync(WelcomeEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de boas-vindas para {Email}", request.Email);

        // Simulação do envio de email
        await Task.Delay(1000, cancellationToken); // Simula o tempo de envio

        // Em um ambiente real, aqui seria implementada a lógica de envio de email
        // usando serviços como SendGrid, Amazon SES, etc.

        _logger.LogInformation("E-mail de boas-vindas enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de boas-vindas enviado
        await _publishEndpoint.Publish(new EventWelcomeEmailSent(
                Guid.NewGuid(),
                request.Email,
                request.UserName),
            cancellationToken);

        return true;
    }

    public async Task<bool> SendRegistrationConfirmationAsync(RegistrationConfirmationEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de confirmação de registro para {Email}", request.Email);

        // Simulação do envio de email
        await Task.Delay(800, cancellationToken);

        _logger.LogInformation("E-mail de confirmação de registro enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de confirmação enviado
        await _publishEndpoint.Publish(new EventRegistrationConfirmationEmailSent(
                Guid.NewGuid(),
                request.Email,
                request.UserName,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }

    public async Task<bool> SendRegistrationFailedAsync(RegistrationFailedEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de falha no registro para {Email}", request.Email);

        // Simulação do envio de email
        await Task.Delay(600, cancellationToken);

        _logger.LogInformation("E-mail de falha no registro enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de falha enviado
        await _publishEndpoint.Publish(new EventRegistrationFailedEmailSent(
                Guid.NewGuid(),
                request.Email,
                request.Reason,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }

    public async Task<bool> SendWelcomeOfferAsync(WelcomeOfferEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enviando e-mail de oferta de boas-vindas para {Email}", request.Email);

        // Simulação do envio de email
        await Task.Delay(1200, cancellationToken);

        _logger.LogInformation("E-mail de oferta de boas-vindas enviado com sucesso para {Email}", request.Email);

        // Publicar evento de e-mail de oferta enviado
        await _publishEndpoint.Publish(new EventWelcomeOfferEmailSent(
                Guid.NewGuid(),
                request.Email,
                request.UserName,
                request.OfferId,
                request.DiscountPercentage,
                DateTime.UtcNow),
            cancellationToken);

        return true;
    }
}