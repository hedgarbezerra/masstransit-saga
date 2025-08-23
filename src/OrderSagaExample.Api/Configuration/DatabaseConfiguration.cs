using Microsoft.EntityFrameworkCore;
using OrderSagaExample.Core.Data;
using OrderSagaExample.Infrastructure.Data;

namespace OrderSagaExample.Api.Configuration;

public static class DatabaseConfiguration
{
    public static async Task EnsureDatabaseCreatedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        
        try
        {
            var sagaContext = scope.ServiceProvider.GetRequiredService<ApplicationSagaDbContext>();
            var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Verificar se as bases de dados existem e criar se necessário
            await sagaContext.Database.EnsureCreatedAsync();
            await applicationContext.Database.EnsureCreatedAsync();

            // Aplicar migrações pendentes
            if ((await sagaContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await sagaContext.Database.MigrateAsync();
            }

            if ((await applicationContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await applicationContext.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            // Log do erro mas não falhar a aplicação se a DB não estiver disponível
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            var logger = loggerFactory?.CreateLogger("DatabaseConfiguration");
            logger?.LogError(ex, "Erro ao configurar base de dados durante o startup");
            
            // Re-lançar apenas se for um erro crítico de configuração
            if (ex.Message.Contains("Invalid object name") || ex.Message.Contains("Login failed"))
            {
                throw;
            }
        }
    }
}
