using SagaPattern.Shared.Infrastructure.Data.Contexts;

namespace SagaPattern.Api.Configuration;

public static class HealthCheckConfiguration
{
    public static IServiceCollection AddHealthChecksConfiguration(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddRabbitMQ(
                configuration.GetConnectionString("RabbitMQ") ?? "amqp://guest:guest@localhost:5672",
                name: "rabbitmq")
            .AddDbContextCheck<SagaDbContext>()
            .AddDbContextCheck<ApplicationDbContext>();

        return services;
    }
}