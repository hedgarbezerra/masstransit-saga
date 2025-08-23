using Microsoft.Extensions.Diagnostics.HealthChecks;
using OrderSagaExample.Core.Data;
using OrderSagaExample.Infrastructure.Data;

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
            .AddDbContextCheck<ApplicationSagaDbContext>(
                "saga-db-context",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "database", "efcore", "saga" })
            .AddDbContextCheck<ApplicationDbContext>(
                "application-db-context",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "database", "efcore", "identity" });

        return services;
    }
}
