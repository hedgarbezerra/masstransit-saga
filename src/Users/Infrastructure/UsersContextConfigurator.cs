using Microsoft.EntityFrameworkCore;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Users.Infrastructure;

public class UsersContextConfigurator : IDbContextConfigurator
{
    public void Configure(ModelBuilder modelBuilder)
    {
        // Configurações específicas do contexto de Users
        modelBuilder.HasDefaultSchema("users");
    }

    public string Schema => "users";
}