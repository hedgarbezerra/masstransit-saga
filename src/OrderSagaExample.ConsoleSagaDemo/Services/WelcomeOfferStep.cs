using OrderSagaExample.ConsoleSagaDemo.Interfaces;
using OrderSagaExample.ConsoleSagaDemo.Models;

namespace OrderSagaExample.ConsoleSagaDemo.Services;

public class WelcomeOfferStep : ISagaStep
{
    public string StepName => "WelcomeOffer";

    public async Task<bool> ExecuteAsync(UserRegistrationSagaState state)
    {
        Console.WriteLine($"🔄 Executando passo: {StepName}");
        
        try
        {
            // Simular criação da oferta
            await Task.Delay(600);
            
            // Simular falha na criação da oferta
            if (state.Email.Contains("offer_fail"))
            {
                throw new InvalidOperationException("Sistema de ofertas indisponível");
            }
            
            state.WelcomeOfferId = Guid.NewGuid();
            state.Status = UserRegistrationSagaStatus.Completed;
            state.CompletedAt = DateTime.UtcNow;
            state.CompletedSteps.Add(StepName);
            
            Console.WriteLine($"✅ Passo {StepName} executado com sucesso. OfferId: {state.WelcomeOfferId}");
            return true;
        }
        catch (Exception ex)
        {
            state.FailureReason = ex.Message;
            state.Status = UserRegistrationSagaStatus.OfferFailed;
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
            // Simular compensação (ex: cancelar oferta criada)
            await Task.Delay(400);
            
            state.WelcomeOfferId = null;
            state.CompletedAt = null;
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
