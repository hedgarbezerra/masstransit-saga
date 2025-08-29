using Microsoft.AspNetCore.Mvc;
using SagaPattern.Users.Common.DTOs;
using SagaPattern.Users.Common.Interfaces;

namespace SagaPattern.Users.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserEmailService _userEmailService;

    public UsersController(IUserEmailService userEmailService)
    {
        _userEmailService = userEmailService;
    }

    [HttpPost("welcome-email")]
    public async Task<IActionResult> SendWelcomeEmail([FromBody] WelcomeEmailRequestDto request)
    {
        try
        {
            var result = await _userEmailService.SendWelcomeEmailAsync(request);

            if (result) return Ok(new { message = "E-mail de boas-vindas enviado com sucesso" });

            return BadRequest(new { message = "Falha ao enviar e-mail de boas-vindas" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("registration-confirmation")]
    public async Task<IActionResult> SendRegistrationConfirmation(
        [FromBody] RegistrationConfirmationEmailRequestDto request)
    {
        try
        {
            var result = await _userEmailService.SendRegistrationConfirmationAsync(request);

            if (result) return Ok(new { message = "E-mail de confirmação enviado com sucesso" });

            return BadRequest(new { message = "Falha ao enviar e-mail de confirmação" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("registration-failed")]
    public async Task<IActionResult> SendRegistrationFailed([FromBody] RegistrationFailedEmailRequestDto request)
    {
        try
        {
            var result = await _userEmailService.SendRegistrationFailedAsync(request);

            if (result) return Ok(new { message = "E-mail de falha enviado com sucesso" });

            return BadRequest(new { message = "Falha ao enviar e-mail de falha" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }

    [HttpPost("welcome-offer")]
    public async Task<IActionResult> SendWelcomeOffer([FromBody] WelcomeOfferEmailRequestDto request)
    {
        try
        {
            var result = await _userEmailService.SendWelcomeOfferAsync(request);

            if (result) return Ok(new { message = "E-mail de oferta enviado com sucesso" });

            return BadRequest(new { message = "Falha ao enviar e-mail de oferta" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno do servidor", error = ex.Message });
        }
    }
}