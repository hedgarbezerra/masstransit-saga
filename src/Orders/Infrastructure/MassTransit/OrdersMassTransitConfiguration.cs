using MassTransit;
using SagaPattern.Orders.Core.Consumers;
using SagaPattern.Orders.Infrastructure.Sagas;

namespace SagaPattern.Orders.Infrastructure.MassTransit;

public static class OrdersMassTransitConfiguration
{
    public static IBusRegistrationConfigurator AddOrdersMassTransit(this IBusRegistrationConfigurator configurator)
    {
        // Registrar State Machines
        configurator.AddSagaStateMachine<OrderStateMachine, OrderState>()
            .EntityFrameworkRepository(r => { r.UsePostgres(); });

        // OfferStateMachine não existe ainda, comentando por enquanto
        // configurator.AddSagaStateMachine<OfferStateMachine, OfferState>()
        //     .EntityFrameworkRepository(r =>
        //     {
        //         r.UsePostgres();
        //     });

        // Registrar Consumers
        configurator.AddConsumer<CreateOrderConsumer>();
        configurator.AddConsumer<ReserveInventoryConsumer>();
        configurator.AddConsumer<ProcessPaymentConsumer>();
        configurator.AddConsumer<CompensateInventoryConsumer>();
        configurator.AddConsumer<CompensatePaymentConsumer>();

        return configurator;
    }
}