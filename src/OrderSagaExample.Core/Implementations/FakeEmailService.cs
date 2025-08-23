namespace OrderSagaExample.Core.Implementations;

using OrderSagaExample.Common;

public class FakeEmailService : IEmailService
{
    public async Task SendWelcomeEmailAsync(string email, string userName)
    {
        // Simulação do envio de email
        await Task.Delay(1000); // Simula o tempo de envio
        
        // Em um ambiente real, aqui seria implementada a lógica de envio de email
        // usando serviços como SendGrid, Amazon SES, etc.
    }
}
