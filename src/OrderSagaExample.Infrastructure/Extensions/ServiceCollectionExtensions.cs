using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderSagaExample.Infrastructure.Data;
using OrderSagaExample.Common.Identity;

namespace OrderSagaExample.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Configurar Entity Framework
        services.AddDbContext<ApplicationSagaDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                x =>
                {
                    x.MigrationsHistoryTable("__EFMigrationsHistory", "saga");
                    x.EnableRetryOnFailure(3, TimeSpan.FromSeconds(30), null);
                    x.CommandTimeout(120);
                }));

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                x =>
                {
                    x.MigrationsHistoryTable("__EFMigrationsHistory", "identity");
                    x.EnableRetryOnFailure(1, TimeSpan.FromSeconds(10), null);
                }));

        // Configurar Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options => 
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}
