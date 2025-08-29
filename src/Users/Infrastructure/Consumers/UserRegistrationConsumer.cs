using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SagaPattern.Shared.Common.Interfaces;
using SagaPattern.Users.Common.Entities;
using SagaPattern.Users.Common.Events;

namespace SagaPattern.Users.Infrastructure.Consumers;

public class UserRegistrationConsumer : IConsumer<EventUserRegistrationInitiated>
{
    private readonly ILogger<UserRegistrationConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRegistrationConsumer(ILogger<UserRegistrationConsumer> logger, ISagaLogger sagaLogger,
        UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _sagaLogger = sagaLogger;
        _userManager = userManager;
    }

    public async Task Consume(ConsumeContext<EventUserRegistrationInitiated> context)
    {
        var correlationId = context.Message.CorrelationId;

        try
        {
            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "EventUserRegistrationInitiated",
                context.Message);

            _logger.LogInformation("Iniciando registro de usuário para {Email} com correlação {CorrelationId}",
                context.Message.Email, correlationId);

            var user = new ApplicationUser
            {
                UserName = context.Message.UserName,
                Email = context.Message.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, context.Message.Password);

            if (!result.Succeeded)
            {
                _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha na criação do usuário");
                _logger.LogError("Erro ao criar usuário para correlação {CorrelationId}", correlationId);

                await context.Publish(new EventUserCreationFailed(correlationId, context.Message.Email,
                    string.Join(", ", result.Errors.Select(e => e.Description))));
                return;
            }

            var userId = user.Id;

            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "EventUserCreated", new { UserId = userId });

            await context.Publish(new EventUserCreated(correlationId, userId, context.Message.Email));

            _logger.LogInformation("Usuário criado com sucesso. UserId: {UserId}, CorrelationId: {CorrelationId}",
                userId, correlationId);
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha na criação do usuário", ex);
            _logger.LogError(ex, "Erro ao criar usuário para correlação {CorrelationId}", correlationId);

            await context.Publish(new EventUserCreationFailed(correlationId, context.Message.Email, ex.Message));
        }
    }
}