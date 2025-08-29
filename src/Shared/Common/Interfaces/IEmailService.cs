namespace SagaPattern.Shared.Common.Interfaces;

/// <summary>
///     Interface genérica para envio de e-mails. Deve ser usada apenas para notificações gerais do sistema.
///     Para e-mails específicos de contexto, use as interfaces específicas (IOrderEmailService, IUserEmailService).
/// </summary>
public interface IEmailService
{
    /// <summary>
    ///     Envia um e-mail genérico usando EmailRequest
    /// </summary>
    Task<bool> SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de notificação do sistema
    /// </summary>
    Task<bool> SendSystemNotificationAsync(string email, string subject, string message,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Envia e-mail de alerta/erro do sistema
    /// </summary>
    Task<bool> SendSystemAlertAsync(string email, string alertType, string message,
        CancellationToken cancellationToken = default);
}

public class EmailRequest
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public List<string>? Cc { get; set; }
    public List<string>? Bcc { get; set; }
    public List<EmailAttachment>? Attachments { get; set; }
}

public class EmailAttachment
{
    public string FileName { get; set; } = string.Empty;
    public byte[] Content { get; set; } = [];
    public string ContentType { get; set; } = "application/octet-stream";
}