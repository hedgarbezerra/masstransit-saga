using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace OrderSagaExample.Api.Configuration;

public static class HealthCheckConfiguration
{
    public static IServiceCollection AddHealthCheckConfiguration(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddSqlServer(
                configuration.GetConnectionString("DefaultConnection") ?? string.Empty,
                healthQuery: "SELECT 1;",
                name: "sql-server",
                failureStatus: HealthStatus.Degraded,
                timeout: TimeSpan.FromSeconds(30),
                tags: new[] { "database", "sql", "ready" })
            .AddRabbitMQ(
                configuration.GetConnectionString("RabbitMQ") ?? "amqp://guest:guest@localhost:5672",
                name: "rabbitmq",
                failureStatus: HealthStatus.Degraded,
                timeout: TimeSpan.FromSeconds(30),
                tags: new[] { "messaging", "rabbitmq", "ready" })
            .AddDbContextCheck<OrderSagaExample.Infrastructure.Data.ApplicationSagaDbContext>(
                "saga-db-context",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "database", "efcore", "saga" })
            .AddDbContextCheck<OrderSagaExample.Infrastructure.Data.ApplicationDbContext>(
                "application-db-context",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "database", "efcore", "identity" });

        return services;
    }
}
