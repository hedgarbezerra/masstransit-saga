using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OrderSagaExample.Common.DTOs.Users;
using OrderSagaExample.Common.Events;
using OrderSagaExample.Common.Identity;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<UsersController> _logger;
    private readonly ISagaLogger _sagaLogger;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        IPublishEndpoint publishEndpoint,
        ILogger<UsersController> logger,
        ISagaLogger sagaLogger)
    {
        _userManager = userManager;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
        _sagaLogger = sagaLogger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegistrationRequest request)
    {
        var correlationId = NewId.NextGuid();
        
        try
        {
            _logger.LogInformation("Iniciando registro de usuário para {Email} com correlação {CorrelationId}", 
                request.Email, correlationId);
            
            _sagaLogger.LogSagaEvent("UserRegistration", correlationId, "RegisterEndpoint", request);
            
            // Iniciar o processo de registro publicando o evento inicial da saga
            await _publishEndpoint.Publish(new UserRegistrationInitiated(
                correlationId,
                request.Email,
                request.UserName,
                request.Password));

            _logger.LogInformation("Saga de registro de usuário iniciada para {Email} com correlação {CorrelationId}", 
                request.Email, correlationId);

            return Ok(new 
            { 
                Message = "User registration saga initiated successfully", 
                CorrelationId = correlationId,
                Status = "Processing",
                EstimatedCompletion = "2-3 minutes"
            });
        }
        catch (Exception ex)
        {
            _sagaLogger.LogSagaError("UserRegistration", correlationId, "Falha no endpoint de registro", ex);
            _logger.LogError(ex, "Erro ao iniciar saga de registro para {Email}", request.Email);
            
            return StatusCode(500, new 
            { 
                Error = "Failed to initiate user registration saga",
                CorrelationId = correlationId
            });
        }
    }

    [HttpGet("status/{correlationId}")]
    public async Task<IActionResult> GetRegistrationStatus(Guid correlationId)
    {
        try
        {
            _logger.LogInformation("Consultando status do registro para correlação {CorrelationId}", correlationId);
            
            // Aqui você poderia consultar o estado da saga no banco de dados
            // Por enquanto, retornamos uma resposta genérica
            return Ok(new 
            { 
                CorrelationId = correlationId,
                Status = "Processing",
                Message = "Registration is being processed. Check logs for detailed status."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao consultar status do registro para correlação {CorrelationId}", correlationId);
            
            return StatusCode(500, new 
            { 
                Error = "Failed to get registration status",
                CorrelationId = correlationId
            });
        }
    }
}
