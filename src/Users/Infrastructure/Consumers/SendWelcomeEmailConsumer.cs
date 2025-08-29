using MassTransit;
using Microsoft.Extensions.Logging;
using SagaPattern.Shared.Common.Interfaces;
using SagaPattern.Users.Common.Commands;
using SagaPattern.Users.Common.DTOs;
using SagaPattern.Users.Common.Events;
using SagaPattern.Users.Common.Interfaces;

namespace SagaPattern.Users.Infrastructure.Consumers;

public class SendWelcomeEmailConsumer : IConsumer<SendWelcomeEmail>
{
    private readonly IUserEmailService _emailService;
    private readonly ILogger<SendWelcomeEmailConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public SendWelcomeEmailConsumer(
        IUserEmailService emailService,
        ILogger<SendWelcomeEmailConsumer> logger,
        ISagaLogger sagaLogger)
    {
        _emailService = emailService;
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    public async Task Consume(ConsumeContext<SendWelcomeEmail> context)
    {
        var correlationId = context.Message.CorrelationId;

        try
        {
            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "SendWelcomeEmail", context.Message);

            _logger.LogInformation("Enviando email de boas-vindas para {Email} com correlação {CorrelationId}",
                context.Message.Email, correlationId);

            var request = new WelcomeEmailRequestDto
            {
                Email = context.Message.Email,
                UserName = context.Message.UserName,
                RegistrationDate = DateTime.UtcNow
            };

            var success = await _emailService.SendWelcomeEmailAsync(request, context.CancellationToken);

            if (success)
            {
                _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "EventWelcomeEmailSent",
                    new { context.Message.Email });

                await context.Publish(new EventWelcomeEmailSent(correlationId, context.Message.Email,
                    context.Message.UserName));

                _logger.LogInformation(
                    "Email de boas-vindas enviado com sucesso para {Email}, CorrelationId: {CorrelationId}",
                    context.Message.Email, correlationId);
            }
            else
            {
                _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha no envio do email de boas-vindas");

                await context.Publish(new EventWelcomeEmailFailed(correlationId, context.Message.Email,
                    "Falha no envio do email"));

                _logger.LogWarning(
                    "Falha no envio do email de boas-vindas para {Email}, CorrelationId: {CorrelationId}",
                    context.Message.Email, correlationId);
            }
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha no envio do email de boas-vindas", ex);
            _logger.LogError(ex, "Erro ao enviar email de boas-vindas para {Email}, CorrelationId: {CorrelationId}",
                context.Message.Email, correlationId);

            await context.Publish(new EventWelcomeEmailFailed(correlationId, context.Message.Email, ex.Message));
        }
    }
}