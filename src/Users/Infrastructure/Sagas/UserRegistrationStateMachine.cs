using MassTransit;
using SagaPattern.Users.Common.Commands;
using SagaPattern.Users.Common.Events;

namespace SagaPattern.Users.Infrastructure.Sagas;

public class UserRegistrationStateMachine : MassTransitStateMachine<UserRegistrationState>
{
    public UserRegistrationStateMachine()
    {
        InstanceState(x => x.CurrentState);

        // Configurar estados
        State(() => AwaitingUserCreation);
        State(() => AwaitingWelcomeEmail);
        State(() => AwaitingWelcomeOffer);
        State(() => UserCreationFailed);
        State(() => EmailFailed);
        State(() => OfferFailed);
        State(() => Completed);

        // Configurar eventos
        Event(() => UserRegistrationInitiatedEvent, x =>
        {
            x.CorrelateById(context => context.Message.CorrelationId);
            x.InsertOnInitial = true;
        });
        Event(() => UserCreatedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => UserCreationFailedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => WelcomeEmailSentEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => WelcomeEmailFailedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => WelcomeOfferCreatedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => WelcomeOfferCreationFailedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

        // Estado inicial
        Initially(
            When(UserRegistrationInitiatedEvent)
                .Then(context =>
                {
                    context.Saga.Email = context.Message.Email;
                    context.Saga.UserName = context.Message.UserName;
                    context.Saga.CreatedAt = DateTime.UtcNow;
                })
                .TransitionTo(AwaitingUserCreation));

        // Aguardando criação do usuário
        During(AwaitingUserCreation,
            When(UserCreatedEvent)
                .Then(context => { context.Saga.UserId = context.Message.UserId; })
                .PublishAsync(context => context.Init<SendWelcomeEmail>(new
                {
                    context.Message.CorrelationId,
                    context.Message.Email,
                    context.Saga.UserName
                }))
                .TransitionTo(AwaitingWelcomeEmail),
            When(UserCreationFailedEvent)
                .Then(context =>
                {
                    context.Saga.FailureReason = context.Message.Reason;
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .TransitionTo(UserCreationFailed));

        // Aguardando envio do email de boas-vindas
        During(AwaitingWelcomeEmail,
            When(WelcomeEmailSentEvent)
                .TransitionTo(AwaitingWelcomeOffer),
            When(WelcomeEmailFailedEvent)
                .Then(context => { context.Saga.FailureReason = context.Message.Reason; })
                .TransitionTo(EmailFailed));

        // Aguardando criação da oferta de boas-vindas
        During(AwaitingWelcomeOffer,
            When(WelcomeOfferCreatedEvent)
                .Then(context =>
                {
                    context.Saga.WelcomeOfferId = context.Message.OfferId;
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .TransitionTo(Completed),
            When(WelcomeOfferCreationFailedEvent)
                .Then(context => { context.Saga.FailureReason = context.Message.Reason; })
                .TransitionTo(OfferFailed));

        // Estados de falha
        During(EmailFailed,
            When(WelcomeOfferCreationFailedEvent)
                .TransitionTo(AwaitingWelcomeOffer));

        SetCompletedWhenFinalized();
    }

    // Estados
    public State AwaitingUserCreation { get; private set; }
    public State AwaitingWelcomeEmail { get; private set; }
    public State AwaitingWelcomeOffer { get; private set; }
    public State UserCreationFailed { get; private set; }
    public State EmailFailed { get; private set; }
    public State OfferFailed { get; private set; }
    public State Completed { get; private set; }

    // Eventos
    public Event<EventUserRegistrationInitiated> UserRegistrationInitiatedEvent { get; private set; }
    public Event<EventUserCreated> UserCreatedEvent { get; private set; }
    public Event<EventUserCreationFailed> UserCreationFailedEvent { get; private set; }
    public Event<EventWelcomeEmailSent> WelcomeEmailSentEvent { get; private set; }
    public Event<EventWelcomeEmailFailed> WelcomeEmailFailedEvent { get; private set; }
    public Event<EventWelcomeOfferCreated> WelcomeOfferCreatedEvent { get; private set; }
    public Event<EventWelcomeOfferCreationFailed> WelcomeOfferCreationFailedEvent { get; private set; }
}