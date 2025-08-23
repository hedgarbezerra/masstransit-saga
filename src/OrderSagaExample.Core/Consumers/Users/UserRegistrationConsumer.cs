using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common;
using OrderSagaExample.Common.Identity;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Consumers.Users;

public class UserRegistrationConsumer : IConsumer<UserRegistrationInitiated>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UserRegistrationConsumer> _logger;
    private readonly ISagaLogger _sagaLogger;

    public UserRegistrationConsumer(ILogger<UserRegistrationConsumer> logger, ISagaLogger sagaLogger,
        UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _sagaLogger = sagaLogger;
        _userManager = userManager;
    }

    public async Task Consume(ConsumeContext<UserRegistrationInitiated> context)
    {
        var correlationId = context.Message.CorrelationId;

        try
        {
            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "UserRegistrationInitiated", context.Message);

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

                await context.Publish(new UserCreationFailed(correlationId, context.Message.Email,
                    string.Join(", ", result.Errors.Select(e => e.Description))));
                return;
            }

            var userId = Guid.NewGuid().ToString();

            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "UserCreated", new { UserId = userId });

            await context.Publish(new UserCreated(correlationId, userId, context.Message.Email));

            _logger.LogInformation("Usuário criado com sucesso. UserId: {UserId}, CorrelationId: {CorrelationId}",
                userId, correlationId);
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha na criação do usuário", ex);
            _logger.LogError(ex, "Erro ao criar usuário para correlação {CorrelationId}", correlationId);

            await context.Publish(new UserCreationFailed(correlationId, context.Message.Email, ex.Message));
        }
    }
}