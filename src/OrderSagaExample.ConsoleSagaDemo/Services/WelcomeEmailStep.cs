using OrderSagaExample.ConsoleSagaDemo.Interfaces;
using OrderSagaExample.ConsoleSagaDemo.Models;

namespace OrderSagaExample.ConsoleSagaDemo.Services;

public class WelcomeEmailStep : ISagaStep
{
    public string StepName => "WelcomeEmail";

    public async Task<bool> ExecuteAsync(UserRegistrationSagaState state)
    {
        Console.WriteLine($"🔄 Executando passo: {StepName}");
        
        try
        {
            // Simular envio de email
            await Task.Delay(800);
            
            // Simular falha de email
            if (state.Email.Contains("invalid"))
            {
                throw new InvalidOperationException("Email inválido ou serviço de email indisponível");
            }
            
            state.Status = UserRegistrationSagaStatus.AwaitingWelcomeOffer;
            state.CompletedSteps.Add(StepName);
            
            Console.WriteLine($"✅ Passo {StepName} executado com sucesso. Email enviado para: {state.Email}");
            return true;
        }
        catch (Exception ex)
        {
            state.FailureReason = ex.Message;
            state.Status = UserRegistrationSagaStatus.EmailFailed;
            state.FailedSteps.Add(StepName);
            
            Console.WriteLine($"❌ Falha no passo {StepName}: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> CompensateAsync(UserRegistrationSagaState state)
    {
        Console.WriteLine($"🔄 Compensando passo: {StepName}");
        
        try
        {
            // Simular compensação (ex: enviar email de cancelamento)
            await Task.Delay(300);
            
            state.CompletedSteps.Remove(StepName);
            
            Console.WriteLine($"✅ Compensação do passo {StepName} executada com sucesso");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Falha na compensação do passo {StepName}: {ex.Message}");
            return false;
        }
    }
}
