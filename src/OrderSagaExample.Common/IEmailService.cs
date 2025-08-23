namespace OrderSagaExample.Common;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string email, string userName);
}
