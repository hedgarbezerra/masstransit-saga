using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderSagaExample.Common;
using OrderSagaExample.Core.Data;
using OrderSagaExample.Core.Implementations;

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
                        3,
                        TimeSpan.FromSeconds(30),
                        TimeSpan.FromSeconds(60),
                        TimeSpan.FromSeconds(2)));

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
        });

        return services;
    }
}