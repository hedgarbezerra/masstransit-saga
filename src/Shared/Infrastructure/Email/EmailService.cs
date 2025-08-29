using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Shared.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly SmtpConfiguration _smtpConfig;

    public EmailService(ILogger<EmailService> logger, IOptions<SmtpConfiguration> smtpConfig)
    {
        _logger = logger;
        _smtpConfig = smtpConfig.Value;
    }

    public async Task<bool> SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Enviando e-mail para {To} com assunto: {Subject}", request.To, request.Subject);

            var message = CreateMimeMessage(request);
            await SendMessageAsync(message, cancellationToken);

            _logger.LogInformation("E-mail enviado com sucesso para {To}", request.To);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar e-mail para {To}", request.To);
            return false;
        }
    }

    public async Task<bool> SendSystemNotificationAsync(string email, string subject, string message,
        CancellationToken cancellationToken = default)
    {
        var request = new EmailRequest
        {
            To = email,
            Subject = subject,
            Body = GenerateSystemNotificationBody(message),
            IsHtml = true
        };

        return await SendEmailAsync(request, cancellationToken);
    }

    public async Task<bool> SendSystemAlertAsync(string email, string alertType, string message,
        CancellationToken cancellationToken = default)
    {
        var request = new EmailRequest
        {
            To = email,
            Subject = $"Alerta do Sistema: {alertType}",
            Body = GenerateSystemAlertBody(alertType, message),
            IsHtml = true
        };

        return await SendEmailAsync(request, cancellationToken);
    }

    public async Task<bool> SendWelcomeEmailAsync(string email, string userName,
        CancellationToken cancellationToken = default)
    {
        var request = new EmailRequest
        {
            To = email,
            Subject = "Bem-vindo ao nosso sistema!",
            Body = GenerateWelcomeEmailBody(userName),
            IsHtml = true
        };

        return await SendEmailAsync(request, cancellationToken);
    }

    public async Task<bool> SendOrderConfirmationAsync(string email, string orderId, decimal amount,
        CancellationToken cancellationToken = default)
    {
        var request = new EmailRequest
        {
            To = email,
            Subject = $"Confirmação do Pedido #{orderId}",
            Body = GenerateOrderConfirmationBody(orderId, amount),
            IsHtml = true
        };

        return await SendEmailAsync(request, cancellationToken);
    }

    private MimeMessage CreateMimeMessage(EmailRequest request)
    {
        var message = new MimeMessage();

        // Configurar remetente
        message.From.Add(new MailboxAddress(_smtpConfig.FromName, _smtpConfig.FromEmail));

        // Configurar destinatário
        message.To.Add(new MailboxAddress("", request.To));

        // Configurar CC
        if (request.Cc?.Any() == true)
            foreach (var ccEmail in request.Cc)
                message.Cc.Add(new MailboxAddress("", ccEmail));

        // Configurar BCC
        if (request.Bcc?.Any() == true)
            foreach (var bccEmail in request.Bcc)
                message.Bcc.Add(new MailboxAddress("", bccEmail));

        // Configurar assunto
        message.Subject = request.Subject;

        // Configurar corpo da mensagem
        var bodyBuilder = new BodyBuilder();

        if (request.IsHtml)
            bodyBuilder.HtmlBody = request.Body;
        else
            bodyBuilder.TextBody = request.Body;

        // Adicionar anexos
        if (request.Attachments?.Any() == true)
            foreach (var attachment in request.Attachments)
            {
                var mimePart = new MimePart(attachment.ContentType)
                {
                    Content = new MimeContent(new MemoryStream(attachment.Content)),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = attachment.FileName
                };

                bodyBuilder.Attachments.Add(mimePart);
            }

        message.Body = bodyBuilder.ToMessageBody();

        return message;
    }

    private async Task SendMessageAsync(MimeMessage message, CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient();

        try
        {
            // Configurar timeout
            client.Timeout = _smtpConfig.Timeout;

            // Conectar ao servidor SMTP
            var secureSocketOptions = _smtpConfig.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
            await client.ConnectAsync(_smtpConfig.Host, _smtpConfig.Port, secureSocketOptions, cancellationToken);

            // Autenticar se necessário
            if (_smtpConfig.RequireAuthentication)
            {
                if (_smtpConfig.UseDefaultCredentials)
                    await client.AuthenticateAsync(CredentialCache.DefaultNetworkCredentials, cancellationToken);
                else
                    await client.AuthenticateAsync(_smtpConfig.Username, _smtpConfig.Password, cancellationToken);
            }

            // Enviar mensagem
            await client.SendAsync(message, cancellationToken);

            // Desconectar
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro durante o envio do e-mail via SMTP");
            throw;
        }
    }

    private static string GenerateWelcomeEmailBody(string userName)
    {
        return $@"
            <html>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f8f9fa; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Bem-vindo ao nosso sistema!</h1>
                        </div>
                        <div class='content'>
                            <h2>Olá, {userName}!</h2>
                            <p>Estamos muito felizes em tê-lo conosco.</p>
                            <p>Seu cadastro foi realizado com sucesso e você já pode começar a usar todas as funcionalidades do nosso sistema.</p>
                            <p>Se você tiver alguma dúvida, não hesite em entrar em contato conosco.</p>
                        </div>
                        <div class='footer'>
                            <p>Este é um e-mail automático, não é necessário respondê-lo.</p>
                        </div>
                    </div>
                </body>
            </html>";
    }

    private static string GenerateOrderConfirmationBody(string orderId, decimal amount)
    {
        return $@"
            <html>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f8f9fa; }}
                        .order-details {{ background-color: white; padding: 15px; margin: 15px 0; border-left: 4px solid #28a745; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Pedido Confirmado</h1>
                        </div>
                        <div class='content'>
                            <h2>Seu pedido foi confirmado!</h2>
                            <div class='order-details'>
                                <p><strong>Número do Pedido:</strong> #{orderId}</p>
                                <p><strong>Valor Total:</strong> R$ {amount:F2}</p>
                                <p><strong>Status:</strong> Confirmado</p>
                            </div>
                            <p>Obrigado pela sua compra! Você receberá atualizações sobre o status do seu pedido.</p>
                        </div>
                        <div class='footer'>
                            <p>Este é um e-mail automático, não é necessário respondê-lo.</p>
                        </div>
                    </div>
                </body>
            </html>";
    }

    private static string GenerateSystemNotificationBody(string message)
    {
        return $@"
            <html>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #17a2b8; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f8f9fa; }}
                        .notification {{ background-color: white; padding: 15px; margin: 15px 0; border-left: 4px solid #17a2b8; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Notificação do Sistema</h1>
                        </div>
                        <div class='content'>
                            <div class='notification'>
                                <p>{message}</p>
                            </div>
                        </div>
                        <div class='footer'>
                            <p>Este é um e-mail automático do sistema, não é necessário respondê-lo.</p>
                        </div>
                    </div>
                </body>
            </html>";
    }

    private static string GenerateSystemAlertBody(string alertType, string message)
    {
        return $@"
            <html>
                <head>
                    <meta charset='utf-8'>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #dc3545; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f8f9fa; }}
                        .alert {{ background-color: white; padding: 15px; margin: 15px 0; border-left: 4px solid #dc3545; }}
                        .alert-type {{ font-weight: bold; color: #dc3545; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Alerta do Sistema</h1>
                        </div>
                        <div class='content'>
                            <div class='alert'>
                                <p class='alert-type'>Tipo de Alerta: {alertType}</p>
                                <p>{message}</p>
                            </div>
                        </div>
                        <div class='footer'>
                            <p>Este é um e-mail automático do sistema, não é necessário respondê-lo.</p>
                        </div>
                    </div>
                </body>
            </html>";
    }
}