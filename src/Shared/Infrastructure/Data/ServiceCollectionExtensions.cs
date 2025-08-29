using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SagaPattern.Shared.Common.Interfaces;
using SagaPattern.Shared.Infrastructure.Data.Contexts;
using SagaPattern.Shared.Infrastructure.Email;

namespace SagaPattern.Shared.Infrastructure.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar SMTP (Mailpit)
        services.Configure<SmtpConfiguration>(options =>
            configuration.GetSection("Smtp").Bind(options));

        // Registrar serviços de e-mail
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }

    public static IServiceCollection AddSharedServices(this IServiceCollection services)
    {
        // Registrar serviços de e-mail (sem configuração automática)
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }

    public static IServiceCollection AddApplicationDbContext(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}