using SagaPattern.Users.Common.DTOs;

namespace SagaPattern.Users.Common.Interfaces;

public interface IUserEmailService
{
    /// <summary>
    ///     Envia e-mail de boas-vindas para novos usuários
    /// </summary>
    Task<bool> SendWelcomeEmailAsync(WelcomeEmailRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de confirmação de registro
    /// </summary>
    Task<bool> SendRegistrationConfirmationAsync(RegistrationConfirmationEmailRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de falha no registro
    /// </summary>
    Task<bool> SendRegistrationFailedAsync(RegistrationFailedEmailRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de oferta de boas-vindas
    /// </summary>
    Task<bool> SendWelcomeOfferAsync(WelcomeOfferEmailRequestDto request,
        CancellationToken cancellationToken = default);
}