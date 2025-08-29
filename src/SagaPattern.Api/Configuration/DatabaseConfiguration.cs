using Microsoft.EntityFrameworkCore;
using SagaPattern.Shared.Infrastructure.Data.Contexts;

namespace SagaPattern.Api.Configuration;

public static class DatabaseConfiguration
{
    public static async Task EnsureDatabaseCreatedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        try
        {
            // Configurar SagaDbContext
            var sagaContext = scope.ServiceProvider.GetRequiredService<SagaDbContext>();
            await sagaContext.Database.EnsureCreatedAsync();

            if ((await sagaContext.Database.GetPendingMigrationsAsync()).Any())
                await sagaContext.Database.MigrateAsync();

            // Configurar ApplicationDbContext (Identity)
            var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await applicationContext.Database.EnsureCreatedAsync();

            if ((await applicationContext.Database.GetPendingMigrationsAsync()).Any())
                await applicationContext.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            // Log do erro mas não falhar a aplicação se a DB não estiver disponível
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            var logger = loggerFactory?.CreateLogger("DatabaseConfiguration");
            logger?.LogError(ex, "Erro ao configurar base de dados durante o startup");

            // Não re-lançar a exceção - apenas logar o erro
            // A aplicação pode funcionar sem o banco de dados para testes
        }
    }
}