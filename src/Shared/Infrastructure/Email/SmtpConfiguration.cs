using System.ComponentModel.DataAnnotations;

namespace SagaPattern.Shared.Infrastructure.Email;

public class SmtpConfiguration
{
    [Required(ErrorMessage = "O host SMTP é obrigatório")]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535, ErrorMessage = "A porta deve estar entre 1 e 65535")]
    public int Port { get; set; } = 587;

    [Required(ErrorMessage = "O nome de usuário é obrigatório")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail do remetente é obrigatório")]
    [EmailAddress(ErrorMessage = "O e-mail do remetente deve ser válido")]
    public string FromEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome do remetente é obrigatório")]
    public string FromName { get; set; } = string.Empty;

    public bool EnableSsl { get; set; } = true;

    public bool UseDefaultCredentials { get; set; } = false;

    public int Timeout { get; set; } = 30000; // 30 segundos

    public bool RequireAuthentication { get; set; } = true;
}