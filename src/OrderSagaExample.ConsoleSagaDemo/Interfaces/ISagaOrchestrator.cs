using OrderSagaExample.Common.Events;
using OrderSagaExample.ConsoleSagaDemo.Models;

namespace OrderSagaExample.ConsoleSagaDemo.Interfaces;

public interface ISagaOrchestrator
{
    Task<UserRegistrationSagaState> StartUserRegistrationAsync(UserRegistrationInitiated request);
    Task<UserRegistrationSagaState> ProcessUserCreatedAsync(UserCreated userCreated);
    Task<UserRegistrationSagaState> ProcessUserCreationFailedAsync(UserCreationFailed userCreationFailed);
    Task<UserRegistrationSagaState> ProcessWelcomeEmailSentAsync(WelcomeEmailSent welcomeEmailSent);
    Task<UserRegistrationSagaState> ProcessWelcomeEmailFailedAsync(WelcomeEmailFailed welcomeEmailFailed);
    Task<UserRegistrationSagaState> ProcessWelcomeOfferCreatedAsync(WelcomeOfferCreated welcomeOfferCreated);

    Task<UserRegistrationSagaState> ProcessWelcomeOfferCreationFailedAsync(
        WelcomeOfferCreationFailed welcomeOfferCreationFailed);
}