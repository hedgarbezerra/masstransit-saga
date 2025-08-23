using OrderSagaExample.ConsoleSagaDemo.Interfaces;
using OrderSagaExample.ConsoleSagaDemo.Services;
using OrderSagaExample.ConsoleSagaDemo.Models;
using OrderSagaExample.Common.Events;

namespace OrderSagaExample.ConsoleSagaDemo;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("🎭 SAGA PATTERN DEMO - Registro de Usuário");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        var orchestrator = new UserRegistrationSagaOrchestrator();

        // Cenário 1: Sucesso completo
        await RunSuccessScenario(orchestrator);
        
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();

        // Cenário 2: Falha na criação do usuário
        await RunUserCreationFailureScenario(orchestrator);
        
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();

        // Cenário 3: Falha no envio de email
        await RunEmailFailureScenario(orchestrator);
        
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();

        // Cenário 4: Falha na criação da oferta
        await RunOfferFailureScenario(orchestrator);

        Console.WriteLine();
        Console.WriteLine("🎉 Demo concluído! Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static async Task RunSuccessScenario(UserRegistrationSagaOrchestrator orchestrator)
    {
        Console.WriteLine("📋 CENÁRIO 1: Sucesso Completo");
        Console.WriteLine("───────────────────────────────");

        var request = new UserRegistrationInitiated(
            Guid.NewGuid(),
            "usuario@exemplo.com",
            "usuario123",
            "Senha123!"
        );

        var result = await orchestrator.StartUserRegistrationAsync(request);
        
        Console.WriteLine();
        Console.WriteLine("📊 RESULTADO:");
        PrintSagaState(result);
    }

    static async Task RunUserCreationFailureScenario(UserRegistrationSagaOrchestrator orchestrator)
    {
        Console.WriteLine("📋 CENÁRIO 2: Falha na Criação do Usuário");
        Console.WriteLine("─────────────────────────────────────────");

        var request = new UserRegistrationInitiated(
            Guid.NewGuid(),
            "duplicate@exemplo.com", // Email que simula duplicação
            "usuario_duplicado",
            "Senha123!"
        );

        var result = await orchestrator.StartUserRegistrationAsync(request);
        
        Console.WriteLine();
        Console.WriteLine("📊 RESULTADO:");
        PrintSagaState(result);
    }

    static async Task RunEmailFailureScenario(UserRegistrationSagaOrchestrator orchestrator)
    {
        Console.WriteLine("📋 CENÁRIO 3: Falha no Envio de Email");
        Console.WriteLine("─────────────────────────────────────");

        var request = new UserRegistrationInitiated(
            Guid.NewGuid(),
            "invalid@exemplo.com", // Email que simula inválido
            "usuario_email_invalido",
            "Senha123!"
        );

        var result = await orchestrator.StartUserRegistrationAsync(request);
        
        Console.WriteLine();
        Console.WriteLine("📊 RESULTADO:");
        PrintSagaState(result);
    }

    static async Task RunOfferFailureScenario(UserRegistrationSagaOrchestrator orchestrator)
    {
        Console.WriteLine("📋 CENÁRIO 4: Falha na Criação da Oferta");
        Console.WriteLine("─────────────────────────────────────────");

        var request = new UserRegistrationInitiated(
            Guid.NewGuid(),
            "offer_fail@exemplo.com", // Email que simula falha na oferta
            "usuario_oferta_falha",
            "Senha123!"
        );

        var result = await orchestrator.StartUserRegistrationAsync(request);
        
        Console.WriteLine();
        Console.WriteLine("📊 RESULTADO:");
        PrintSagaState(result);
    }

    static void PrintSagaState(UserRegistrationSagaState state)
    {
        Console.WriteLine($"🆔 CorrelationId: {state.CorrelationId}");
        Console.WriteLine($"📧 Email: {state.Email}");
        Console.WriteLine($"👤 UserName: {state.UserName}");
        Console.WriteLine($"🆔 UserId: {state.UserId}");
        Console.WriteLine($"🎁 WelcomeOfferId: {state.WelcomeOfferId}");
        Console.WriteLine($"📊 Status: {state.Status}");
        Console.WriteLine($"📅 CreatedAt: {state.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"✅ CompletedAt: {state.CompletedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"❌ FailureReason: {state.FailureReason ?? "N/A"}");
        Console.WriteLine($"✅ Passos Concluídos: {string.Join(", ", state.CompletedSteps)}");
        Console.WriteLine($"❌ Passos Falharam: {string.Join(", ", state.FailedSteps)}");
        
        Console.WriteLine();
        Console.WriteLine($"🎯 Status Final: {GetStatusEmoji(state.Status)} {state.Status}");
    }

    static string GetStatusEmoji(UserRegistrationSagaStatus status)
    {
        return status switch
        {
            UserRegistrationSagaStatus.Completed => "✅",
            UserRegistrationSagaStatus.UserCreationFailed => "❌",
            UserRegistrationSagaStatus.EmailFailed => "❌",
            UserRegistrationSagaStatus.OfferFailed => "❌",
            _ => "🔄"
        };
    }
}
