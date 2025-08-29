using MassTransit;
using SagaPattern.Users.Core.Consumers;
using SagaPattern.Users.Infrastructure.Sagas;

namespace SagaPattern.Users.Infrastructure.MassTransit;

public static class UsersMassTransitConfiguration
{
    public static IBusRegistrationConfigurator AddUsersMassTransit(this IBusRegistrationConfigurator configurator)
    {
        // Registrar State Machines
        configurator.AddSagaStateMachine<UserRegistrationStateMachine, UserRegistrationState>()
            .EntityFrameworkRepository(r => { r.UsePostgres(); });

        // Registrar Consumers
        configurator.AddConsumer<UserRegistrationConsumer>();
        configurator.AddConsumer<UserCreationFailedConsumer>();
        configurator.AddConsumer<SendWelcomeEmailConsumer>();
        configurator.AddConsumer<CreateWelcomeOfferConsumer>();

        return configurator;
    }
}