using Microsoft.Extensions.DependencyInjection;
using SagaPattern.Users.Common.Interfaces;
using SagaPattern.Users.Core.Implementations;

namespace SagaPattern.Users.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUsersServices(this IServiceCollection services)
    {
        // Registrar implementações dos serviços
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IUserEmailService, UserEmailService>();

        return services;
    }
}