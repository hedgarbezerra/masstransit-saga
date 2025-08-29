namespace SagaPattern.Users.Common.Interfaces;

public interface IWelcomeEmailService
{
    Task SendWelcomeEmailAsync(string email, string userName);
}