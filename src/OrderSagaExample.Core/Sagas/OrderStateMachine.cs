using MassTransit;
using OrderSagaExample.Common.Commands;
using OrderSagaExample.Common.Events;

namespace OrderSagaExample.Core.Sagas;

public class OrderStateMachine : MassTransitStateMachine<OrderState>
{
    // States
    public State SubmittingOrder { get; private set; } = null!;
    public State ReservingInventory { get; private set; } = null!;
    public State ProcessingPayment { get; private set; } = null!;
    public State CreatingOrder { get; private set; } = null!;
    public State Completed { get; private set; } = null!;
    public State Failed { get; private set; } = null!;
    public State Compensating { get; private set; } = null!;

    // Events
    public Event<OrderSubmitted> OrderSubmitted { get; private set; } = null!;
    public Event<InventoryReserved> InventoryReserved { get; private set; } = null!;
    public Event<InventoryReservationFailed> InventoryReservationFailed { get; private set; } = null!;
    public Event<PaymentProcessed> PaymentProcessed { get; private set; } = null!;
    public Event<PaymentFailed> PaymentFailed { get; private set; } = null!;
    public Event<OrderCreated> OrderCreated { get; private set; } = null!;
    public Event<OrderCreationFailed> OrderCreationFailed { get; private set; } = null!;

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
                    CorrelationId = context.Saga.CorrelationId,
                    ProductIds = context.Message.ProductIds
                }))
                .TransitionTo(ReservingInventory)
        );

        // Reservando inventário
        During(ReservingInventory,
            When(InventoryReserved)
                .PublishAsync(context => context.Init<ProcessPayment>(new
                {
                    CorrelationId = context.Saga.CorrelationId,
                    CustomerId = context.Saga.CustomerId,
                    Amount = context.Saga.Amount
                }))
                .TransitionTo(ProcessingPayment),
            
            When(InventoryReservationFailed)
                .Then(context =>
                {
                    context.Saga.FailureReason = context.Message.Reason;
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .PublishAsync(context => context.Init<OrderFailed>(new
                {
                    CorrelationId = context.Saga.CorrelationId,
                    Reason = context.Message.Reason
                }))
                .TransitionTo(Failed)
        );

        // Processando pagamento
        During(ProcessingPayment,
            When(PaymentProcessed)
                .Then(context =>
                {
                    context.Saga.PaymentTransactionId = context.Message.TransactionId;
                })
                .PublishAsync(context => context.Init<CreateOrder>(new
                {
                    CorrelationId = context.Saga.CorrelationId,
                    OrderId = context.Saga.OrderId,
                    CustomerId = context.Saga.CustomerId,
                    Amount = context.Saga.Amount,
                    ProductIds = context.Saga.ProductIds
                }))
                .TransitionTo(CreatingOrder),
            
            When(PaymentFailed)
                .Then(context =>
                {
                    context.Saga.FailureReason = context.Message.Reason;
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .PublishAsync(context => context.Init<CompensateInventory>(new
                {
                    CorrelationId = context.Saga.CorrelationId,
                    ProductIds = context.Saga.ProductIds
                }))
                .TransitionTo(Compensating)
        );

        // Criando pedido
        During(CreatingOrder,
            When(OrderCreated)
                .Then(context =>
                {
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .PublishAsync(context => context.Init<OrderCompleted>(new
                {
                    CorrelationId = context.Saga.CorrelationId
                }))
                .TransitionTo(Completed),
            
            When(OrderCreationFailed)
                .Then(context =>
                {
                    context.Saga.FailureReason = context.Message.Reason;
                    context.Saga.CompletedAt = DateTime.UtcNow;
                })
                .PublishAsync(context => context.Init<CompensatePayment>(new
                {
                    CorrelationId = context.Saga.CorrelationId,
                    TransactionId = context.Saga.PaymentTransactionId,
                    CustomerId = context.Saga.CustomerId,
                    Amount = context.Saga.Amount
                }))
                .TransitionTo(Compensating)
        );

        // Estado de compensação
        During(Compensating,
            Ignore(PaymentProcessed),
            Ignore(InventoryReserved),
            Ignore(OrderCreated)
        );

        SetCompletedWhenFinalized();
    }
}