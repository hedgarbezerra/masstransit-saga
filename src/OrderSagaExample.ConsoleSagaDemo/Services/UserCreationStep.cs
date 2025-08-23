using OrderSagaExample.ConsoleSagaDemo.Interfaces;
using OrderSagaExample.ConsoleSagaDemo.Models;

namespace OrderSagaExample.ConsoleSagaDemo.Services;

public class UserCreationStep : ISagaStep
{
    public string StepName => "UserCreation";

    public async Task<bool> ExecuteAsync(UserRegistrationSagaState state)
    {
        Console.WriteLine($"🔄 Executando passo: {StepName}");
        
        try
        {
            // Simular criação do usuário
            await Task.Delay(1000);
            
            // Simular validação de email duplicado
            if (state.Email.Contains("duplicate"))
            {
                throw new InvalidOperationException("Email já existe no sistema");
            }
            
            // Simular validação de senha fraca
            if (state.UserName.Contains("weak"))
            {
                throw new InvalidOperationException("Senha muito fraca");
            }
            
            state.UserId = Guid.NewGuid().ToString();
            state.Status = UserRegistrationSagaStatus.AwaitingWelcomeEmail;
            state.CompletedSteps.Add(StepName);
            
            Console.WriteLine($"✅ Passo {StepName} executado com sucesso. UserId: {state.UserId}");
            return true;
        }
        catch (Exception ex)
        {
            state.FailureReason = ex.Message;
            state.Status = UserRegistrationSagaStatus.UserCreationFailed;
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
            // Simular compensação (ex: remover usuário criado)
            await Task.Delay(500);
            
            state.UserId = string.Empty;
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
