using Microsoft.EntityFrameworkCore;
using SagaPattern.Orders.Infrastructure.MassTransit;
using SagaPattern.Shared.Infrastructure.Data.Contexts;
using SagaPattern.Shared.Infrastructure.MassTransit;
using SagaPattern.Users.Infrastructure.MassTransit;

namespace SagaPattern.Api.Configuration;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddMassTransitConfiguration(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuração global do MassTransit
        services.AddMassTransitGlobal(configuration, configurator =>
        {
            // Configuração específica do contexto Orders
            configurator.AddOrdersMassTransit();

            // Configuração específica do contexto Users
            configurator.AddUsersMassTransit();
        });

        // Configurar Entity Framework para o SagaDbContext
        services.AddDbContext<SagaDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        return services;
    }
}