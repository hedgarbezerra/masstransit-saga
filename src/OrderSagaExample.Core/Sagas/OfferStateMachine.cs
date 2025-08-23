using MassTransit;
using OrderSagaExample.Common.Events;

namespace OrderSagaExample.Core.Sagas;

public class OfferStateMachine : MassTransitStateMachine<OfferState>
{
    public OfferStateMachine()
    {
        InstanceState(x => x.CurrentState);

        // Configurar estados
        State(() => Created);
        State(() => Active);
        State(() => Expired);

        Event(() => OfferCreatedEvent, x =>
        {
            x.CorrelateById(context => context.Message.CorrelationId);
            x.InsertOnInitial = true;
        });
        Event(() => OfferActivatedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => OfferExpiredEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => OfferAppliedToOrderEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

        Initially(
            When(OfferCreatedEvent)
                .Then(context =>
                {
                    context.Saga.OfferId = context.Message.OfferId;
                    context.Saga.DiscountPercentage = context.Message.DiscountPercentage;
                    context.Saga.ValidUntil = context.Message.ValidUntil;
                    context.Saga.ApplicableProductIds = context.Message.ApplicableProductIds;
                    context.Saga.CreatedAt = DateTime.UtcNow;
                    context.Saga.IsActive = false;
                })
                .TransitionTo(Created));

        During(Created,
            When(OfferActivatedEvent)
                .Then(context =>
                {
                    context.Saga.IsActive = true;
                    context.Saga.UpdatedAt = DateTime.UtcNow;
                })
                .TransitionTo(Active));

        During(Active,
            When(OfferExpiredEvent)
                .Then(context =>
                {
                    context.Saga.IsActive = false;
                    context.Saga.UpdatedAt = DateTime.UtcNow;
                })
                .TransitionTo(Expired),
            
            When(OfferAppliedToOrderEvent)
                .Then(context =>
                {
                    context.Saga.UpdatedAt = DateTime.UtcNow;
                }));
    }

    public State Created { get; private set; }
    public State Active { get; private set; }
    public State Expired { get; private set; }

    public Event<OfferCreated> OfferCreatedEvent { get; private set; }
    public Event<OfferActivated> OfferActivatedEvent { get; private set; }
    public Event<OfferExpired> OfferExpiredEvent { get; private set; }
    public Event<OfferAppliedToOrder> OfferAppliedToOrderEvent { get; private set; }
}
