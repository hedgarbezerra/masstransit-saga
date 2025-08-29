using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SagaPattern.Shared.Common.Interfaces;
using SagaPattern.Shared.Infrastructure.Data.Contexts;

namespace SagaPattern.Shared.Infrastructure.MassTransit;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddMassTransitGlobal(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator>? configureBus = null)
    {
        services.AddMassTransit(x =>
        {
            // Configuração global do RabbitMQ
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

                // Configurar endpoints
                cfg.ConfigureEndpoints(context);

                // Configuração adicional personalizada
                configureBus?.Invoke(x);
            });

            // Configuração do Entity Framework para sagas
            x.AddEntityFrameworkOutbox<SagaDbContext>(o =>
            {
                o.UsePostgres();
                o.UseBusOutbox();
            });

            x.SetKebabCaseEndpointNameFormatter();
        });

        // Registrar ISagaLogger
        services.AddScoped<ISagaLogger, SagaLogger>();

        return services;
    }
}

public class RabbitMqConfiguration
{
    public string Host { get; set; } = "localhost";
    public string VirtualHost { get; set; } = "/";
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
}