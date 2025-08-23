using MassTransit;
using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderSagaExample.Core.Implementations;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Consumers.Orders;
using OrderSagaExample.Core.Consumers.Payments;
using OrderSagaExample.Core.Consumers.Users;
using OrderSagaExample.Core.Data;
using OrderSagaExample.Core.Sagas;
using OrderSagaExample.Core.Services;

namespace OrderSagaExample.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IEmailService, FakeEmailService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
    
    public static IServiceCollection AddMassTransitConfiguration(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Configurar Entity Framework
        services.AddScoped<ApplicationSagaDbContext>();
        services.AddDbContext<ApplicationSagaDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                x =>
                {
                    x.MigrationsHistoryTable("__EFMigrationsHistory", "saga");
                    x.EnableRetryOnFailure(3, TimeSpan.FromSeconds(30), null);
                    x.CommandTimeout(120);
                }));
        
        // Registrar o logger de sagas para os consumers
        services.AddScoped<ISagaLogger, SagaLogger>();

        services.AddMassTransit(x =>
        {
            // Configurar RabbitMQ
            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitMqConnection = configuration.GetConnectionString("RabbitMQ") 
                                         ?? "amqp://guest:guest@localhost:5672";
                
                cfg.Host(new Uri(rabbitMqConnection), host =>
                {
                    host.Username("guest");
                    host.Password("guest");
                    host.Heartbeat(TimeSpan.FromSeconds(30));
                    host.RequestedConnectionTimeout(TimeSpan.FromSeconds(30));
                });

                // Configurar serialização Newtonsoft JSON
                cfg.UseNewtonsoftJsonSerializer();

                // Configurar políticas de retry globais
                cfg.UseMessageRetry(r => 
                    r.Exponential(
                        retryLimit: 3, 
                        minInterval: TimeSpan.FromSeconds(30), 
                        maxInterval: TimeSpan.FromSeconds(60), 
                        intervalDelta: TimeSpan.FromSeconds(2)));

                // Configurar circuit breaker
                cfg.UseCircuitBreaker(cb =>
                {
                    cb.TrackingPeriod = TimeSpan.FromMinutes(1);
                    cb.TripThreshold = 15;
                    cb.ActiveThreshold = 10;
                    cb.ResetInterval = TimeSpan.FromMinutes(3);
                });

                // Configurar outbox para mensagens (alternativa ao delayed redelivery)
                cfg.UseInMemoryOutbox(context);

                // Configurar política global para mensagens órfãs (removido temporariamente)
                // cfg.UseConsumeFilter(typeof(IgnoreOrphanMessagesFilter<>), context);

                // Configurar endpoints para cada consumer
                cfg.ConfigureEndpoints(context);
            });
            x.SetKebabCaseEndpointNameFormatter();
            // Configurar User Registration State Machine
            x.AddSagaStateMachine<UserRegistrationStateMachine, UserRegistrationState>()
                .EntityFrameworkRepository(r =>
                {
                    r.ExistingDbContext<ApplicationSagaDbContext>();
                    r.LockStatementProvider = new SqlServerLockStatementProvider();
                });

            // Configurar Order State Machine
            x.AddSagaStateMachine<OrderStateMachine, OrderState>()
                .EntityFrameworkRepository(r =>
                {
                    r.ExistingDbContext<ApplicationSagaDbContext>();
                    r.LockStatementProvider = new SqlServerLockStatementProvider();
                });

            // Configurar Offer State Machine
            x.AddSagaStateMachine<OfferStateMachine, OfferState>()
                .EntityFrameworkRepository(r =>
                {
                    r.ExistingDbContext<ApplicationSagaDbContext>();
                    r.LockStatementProvider = new SqlServerLockStatementProvider();
                });

            // Adicionar Consumers organizados por contexto
            
            // Users
            x.AddConsumer<UserRegistrationConsumer>();
            x.AddConsumer<UserCreationFailedConsumer>();
            x.AddConsumer<SendWelcomeEmailConsumer>();
            x.AddConsumer<CreateWelcomeOfferConsumer>();
            
            // Orders
            x.AddConsumer<CreateOrderConsumer>();
            x.AddConsumer<ReserveInventoryConsumer>();
            x.AddConsumer<CompensateInventoryConsumer>();
            
            // Payments
            x.AddConsumer<ProcessPaymentConsumer>();
            x.AddConsumer<CompensatePaymentConsumer>();
        });

        return services;
    }
}
