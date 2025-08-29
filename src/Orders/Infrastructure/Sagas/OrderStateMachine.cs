using MassTransit;
using OrderSagaExample.Common.Commands;
using SagaPattern.Orders.Common.Events;

namespace SagaPattern.Orders.Infrastructure.Sagas;

public class OrderStateMachine : MassTransitStateMachine<OrderState>
{
    public OrderStateMachine()
    {
        // Configurar correlação
        InstanceState(x => x.CurrentState);

        // Configurar estados
        State(() => SubmittingOrder);
        State(() => ReservingInventory);
        State(() => ProcessingPayment);
        State(() => CreatingOrder);
        State(() => Completed);
        State(() => Failed);
        State(() => Compensating);

        Event(() => OrderSubmitted, x =>
        {
            x.CorrelateById(context => context.Message.CorrelationId);
            x.InsertOnInitial = true;
        });
        Event(() => InventoryReserved, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => InventoryReservationFailed, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => PaymentProcessed, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => PaymentFailed, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => OrderCreated, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => OrderCreationFailed, x => x.CorrelateById(context => context.Message.CorrelationId));

        // Estado inicial - Submissão do pedido
        Initially(
            When(OrderSubmitted)
                .Then(context =>
                {
                    context.Saga.OrderId = context.Message.OrderId;
                    context.Saga.CustomerId = context.Message.CustomerId;
                    context.Saga.Amount = context.Message.Amount;
                    context.Saga.ProductIds = context.Message.ProductIds;
                    context.Saga.CreatedAt = DateTime.UtcNow;
                })
                .PublishAsync(context => context.Init<ReserveInventory>(new
                {
                    context.Message.CorrelationId,
                    context.Message.ProductIds
                }))
                .TransitionTo(ReservingInventory));

        // Aguardando reserva de inventário
        During(ReservingInventory,
            When(InventoryReserved)
                .PublishAsync(context => context.Init<ProcessPayment>(new
                {
                    context.Message.CorrelationId,
                    context.Saga.Amount,
                    context.Saga.CustomerId
                }))
                .TransitionTo(ProcessingPayment),
            When(InventoryReservationFailed)
                .Then(context =>
                {
                    context.Saga.FailureReason = context.Message.Reason;
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .TransitionTo(Failed));

        // Aguardando processamento do pagamento
        During(ProcessingPayment,
            When(PaymentProcessed)
                .Then(context => { context.Saga.PaymentTransactionId = context.Message.TransactionId; })
                .PublishAsync(context => context.Init<CreateOrder>(new
                {
                    context.Message.CorrelationId,
                    context.Saga.OrderId,
                    context.Saga.CustomerId,
                    context.Saga.ProductIds,
                    context.Saga.Amount
                }))
                .TransitionTo(CreatingOrder),
            When(PaymentFailed)
                .Then(context => { context.Saga.FailureReason = context.Message.Reason; })
                .PublishAsync(context => context.Init<CompensateInventory>(new
                {
                    context.Message.CorrelationId,
                    context.Saga.ProductIds
                }))
                .TransitionTo(Compensating));

        // Aguardando criação do pedido
        During(CreatingOrder,
            When(OrderCreated)
                .Then(context => { context.Saga.CompletedAt = DateTime.UtcNow; })
                .TransitionTo(Completed),
            When(OrderCreationFailed)
                .Then(context => { context.Saga.FailureReason = context.Message.Reason; })
                .PublishAsync(context => context.Init<CompensatePayment>(new
                {
                    context.Message.CorrelationId,
                    context.Saga.PaymentTransactionId
                }))
                .TransitionTo(Compensating));

        // Compensação
        During(Compensating,
            When(InventoryReservationFailed)
                .Then(context => { context.Saga.CompletedAt = DateTime.UtcNow; })
                .TransitionTo(Failed),
            When(PaymentFailed)
                .Then(context => { context.Saga.CompletedAt = DateTime.UtcNow; })
                .TransitionTo(Failed));

        SetCompletedWhenFinalized();
    }

    // States
    public State SubmittingOrder { get; } = null!;
    public State ReservingInventory { get; } = null!;
    public State ProcessingPayment { get; } = null!;
    public State CreatingOrder { get; } = null!;
    public State Completed { get; } = null!;
    public State Failed { get; } = null!;
    public State Compensating { get; } = null!;

    // Events
    public Event<EventOrderSubmitted> OrderSubmitted { get; } = null!;
    public Event<EventInventoryReserved> InventoryReserved { get; } = null!;
    public Event<EventInventoryReservationFailed> InventoryReservationFailed { get; } = null!;
    public Event<EventPaymentProcessed> PaymentProcessed { get; } = null!;
    public Event<EventPaymentFailed> PaymentFailed { get; } = null!;
    public Event<EventOrderCreated> OrderCreated { get; } = null!;
    public Event<EventOrderCreationFailed> OrderCreationFailed { get; } = null!;
}