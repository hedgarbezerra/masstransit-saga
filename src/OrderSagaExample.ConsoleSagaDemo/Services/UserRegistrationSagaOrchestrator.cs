using OrderSagaExample.ConsoleSagaDemo.Interfaces;
using OrderSagaExample.ConsoleSagaDemo.Models;
using OrderSagaExample.ConsoleSagaDemo.Services;
using OrderSagaExample.Common.Events;

namespace OrderSagaExample.ConsoleSagaDemo.Services;

public class UserRegistrationSagaOrchestrator : ISagaOrchestrator
{
    private readonly Dictionary<Guid, UserRegistrationSagaState> _sagaStates = new();
    private readonly UserCreationStep _userCreationStep;
    private readonly WelcomeEmailStep _welcomeEmailStep;
    private readonly WelcomeOfferStep _welcomeOfferStep;

    public UserRegistrationSagaOrchestrator()
    {
        _userCreationStep = new UserCreationStep();
        _welcomeEmailStep = new WelcomeEmailStep();
        _welcomeOfferStep = new WelcomeOfferStep();
    }

    public async Task<UserRegistrationSagaState> StartUserRegistrationAsync(UserRegistrationInitiated request)
    {
        Console.WriteLine($"🚀 Iniciando Saga de Registro de Usuário - CorrelationId: {request.CorrelationId}");
        
        var state = new UserRegistrationSagaState
        {
            CorrelationId = request.CorrelationId,
            Email = request.Email,
            UserName = request.UserName,
            Status = UserRegistrationSagaStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        _sagaStates[request.CorrelationId] = state;

        // Executar primeiro passo
        state.Status = UserRegistrationSagaStatus.AwaitingUserCreation;
        var success = await _userCreationStep.ExecuteAsync(state);

        if (!success)
        {
            Console.WriteLine($"❌ Saga falhou no primeiro passo. Status: {state.Status}");
            return state;
        }

        // Simular publicação do evento UserCreated
        await SimulateUserCreatedEvent(request.CorrelationId, state.UserId, request.Email);

        return state;
    }

    public async Task<UserRegistrationSagaState> ProcessUserCreatedAsync(UserCreated userCreated)
    {
        Console.WriteLine($"📧 Processando UserCreated - CorrelationId: {userCreated.CorrelationId}");
        
        if (!_sagaStates.TryGetValue(userCreated.CorrelationId, out var state))
        {
            throw new InvalidOperationException($"Saga state não encontrado para CorrelationId: {userCreated.CorrelationId}");
        }

        state.UserId = userCreated.UserId;
        state.Status = UserRegistrationSagaStatus.AwaitingWelcomeEmail;

        // Executar passo de email
        var success = await _welcomeEmailStep.ExecuteAsync(state);

        if (!success)
        {
            Console.WriteLine($"❌ Saga falhou no passo de email. Status: {state.Status}");
            return state;
        }

        // Simular publicação do evento WelcomeEmailSent
        await SimulateWelcomeEmailSentEvent(userCreated.CorrelationId, userCreated.Email);

        return state;
    }

    public async Task<UserRegistrationSagaState> ProcessUserCreationFailedAsync(UserCreationFailed userCreationFailed)
    {
        Console.WriteLine($"❌ Processando UserCreationFailed - CorrelationId: {userCreationFailed.CorrelationId}");
        
        if (!_sagaStates.TryGetValue(userCreationFailed.CorrelationId, out var state))
        {
            throw new InvalidOperationException($"Saga state não encontrado para CorrelationId: {userCreationFailed.CorrelationId}");
        }

        state.FailureReason = userCreationFailed.Reason;
        state.Status = UserRegistrationSagaStatus.UserCreationFailed;
        state.CompletedAt = DateTime.UtcNow;

        Console.WriteLine($"❌ Saga finalizado com falha na criação do usuário: {userCreationFailed.Reason}");
        return state;
    }

    public async Task<UserRegistrationSagaState> ProcessWelcomeEmailSentAsync(WelcomeEmailSent welcomeEmailSent)
    {
        Console.WriteLine($"📧 Processando WelcomeEmailSent - CorrelationId: {welcomeEmailSent.CorrelationId}");
        
        if (!_sagaStates.TryGetValue(welcomeEmailSent.CorrelationId, out var state))
        {
            throw new InvalidOperationException($"Saga state não encontrado para CorrelationId: {welcomeEmailSent.CorrelationId}");
        }

        state.Status = UserRegistrationSagaStatus.AwaitingWelcomeOffer;

        // Executar passo de oferta
        var success = await _welcomeOfferStep.ExecuteAsync(state);

        if (!success)
        {
            Console.WriteLine($"❌ Saga falhou no passo de oferta. Status: {state.Status}");
            return state;
        }

        // Simular publicação do evento WelcomeOfferCreated
        await SimulateWelcomeOfferCreatedEvent(welcomeEmailSent.CorrelationId, state.WelcomeOfferId!.Value);

        return state;
    }

    public async Task<UserRegistrationSagaState> ProcessWelcomeEmailFailedAsync(WelcomeEmailFailed welcomeEmailFailed)
    {
        Console.WriteLine($"❌ Processando WelcomeEmailFailed - CorrelationId: {welcomeEmailFailed.CorrelationId}");
        
        if (!_sagaStates.TryGetValue(welcomeEmailFailed.CorrelationId, out var state))
        {
            throw new InvalidOperationException($"Saga state não encontrado para CorrelationId: {welcomeEmailFailed.CorrelationId}");
        }

        state.FailureReason = welcomeEmailFailed.Reason;
        state.Status = UserRegistrationSagaStatus.EmailFailed;

        // Compensar passos anteriores
        await CompensatePreviousSteps(state);

        Console.WriteLine($"❌ Saga finalizado com falha no email: {welcomeEmailFailed.Reason}");
        return state;
    }

    public async Task<UserRegistrationSagaState> ProcessWelcomeOfferCreatedAsync(WelcomeOfferCreated welcomeOfferCreated)
    {
        Console.WriteLine($"🎁 Processando WelcomeOfferCreated - CorrelationId: {welcomeOfferCreated.CorrelationId}");
        
        if (!_sagaStates.TryGetValue(welcomeOfferCreated.CorrelationId, out var state))
        {
            throw new InvalidOperationException($"Saga state não encontrado para CorrelationId: {welcomeOfferCreated.CorrelationId}");
        }

        state.WelcomeOfferId = welcomeOfferCreated.OfferId;
        state.Status = UserRegistrationSagaStatus.Completed;
        state.CompletedAt = DateTime.UtcNow;

        Console.WriteLine($"✅ Saga finalizado com sucesso! OfferId: {welcomeOfferCreated.OfferId}");
        return state;
    }

    public async Task<UserRegistrationSagaState> ProcessWelcomeOfferCreationFailedAsync(WelcomeOfferCreationFailed welcomeOfferCreationFailed)
    {
        Console.WriteLine($"❌ Processando WelcomeOfferCreationFailed - CorrelationId: {welcomeOfferCreationFailed.CorrelationId}");
        
        if (!_sagaStates.TryGetValue(welcomeOfferCreationFailed.CorrelationId, out var state))
        {
            throw new InvalidOperationException($"Saga state não encontrado para CorrelationId: {welcomeOfferCreationFailed.CorrelationId}");
        }

        state.FailureReason = welcomeOfferCreationFailed.Reason;
        state.Status = UserRegistrationSagaStatus.OfferFailed;

        // Compensar passos anteriores
        await CompensatePreviousSteps(state);

        Console.WriteLine($"❌ Saga finalizado com falha na oferta: {welcomeOfferCreationFailed.Reason}");
        return state;
    }

    private async Task CompensatePreviousSteps(UserRegistrationSagaState state)
    {
        Console.WriteLine($"🔄 Iniciando compensação dos passos anteriores...");
        
        // Compensar na ordem reversa
        if (state.CompletedSteps.Contains("WelcomeEmail"))
        {
            await _welcomeEmailStep.CompensateAsync(state);
        }
        
        if (state.CompletedSteps.Contains("UserCreation"))
        {
            await _userCreationStep.CompensateAsync(state);
        }
    }

    private async Task SimulateUserCreatedEvent(Guid correlationId, string userId, string email)
    {
        await Task.Delay(100);
        var userCreated = new UserCreated(correlationId, userId, email);
        await ProcessUserCreatedAsync(userCreated);
    }

    private async Task SimulateWelcomeEmailSentEvent(Guid correlationId, string email)
    {
        await Task.Delay(100);
        var welcomeEmailSent = new WelcomeEmailSent(correlationId, email);
        await ProcessWelcomeEmailSentAsync(welcomeEmailSent);
    }

    private async Task SimulateWelcomeOfferCreatedEvent(Guid correlationId, Guid offerId)
    {
        await Task.Delay(100);
        var welcomeOfferCreated = new WelcomeOfferCreated(correlationId, offerId, 10.0m);
        await ProcessWelcomeOfferCreatedAsync(welcomeOfferCreated);
    }

    public UserRegistrationSagaState? GetSagaState(Guid correlationId)
    {
        return _sagaStates.TryGetValue(correlationId, out var state) ? state : null;
    }

    public IEnumerable<UserRegistrationSagaState> GetAllSagaStates()
    {
        return _sagaStates.Values;
    }
}
