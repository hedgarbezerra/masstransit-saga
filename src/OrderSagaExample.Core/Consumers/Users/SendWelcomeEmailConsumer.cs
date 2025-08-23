using MassTransit;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Users;

public class SendWelcomeEmailConsumer : IConsumer<SendWelcomeEmail>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<SendWelcomeEmailConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public SendWelcomeEmailConsumer(
        IEmailService emailService, 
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

            await _emailService.SendWelcomeEmailAsync(context.Message.Email, context.Message.UserName);
            
            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "WelcomeEmailSent", new { Email = context.Message.Email });
            
            await context.Publish(new WelcomeEmailSent(correlationId, context.Message.Email));
            
            _logger.LogInformation("Email de boas-vindas enviado com sucesso para {Email}, CorrelationId: {CorrelationId}", 
                context.Message.Email, correlationId);
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha no envio do email de boas-vindas", ex);
            _logger.LogError(ex, "Erro ao enviar email de boas-vindas para {Email}, CorrelationId: {CorrelationId}", 
                context.Message.Email, correlationId);
            
            await context.Publish(new WelcomeEmailFailed(correlationId, context.Message.Email, ex.Message));
        }
    }
}
