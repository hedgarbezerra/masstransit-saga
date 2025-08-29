using Microsoft.EntityFrameworkCore;
using SagaPattern.Shared.Common.Interfaces;

namespace SagaPattern.Orders.Infrastructure;

public class OrdersContextConfigurator : IDbContextConfigurator
{
    public void Configure(ModelBuilder modelBuilder)
    {
        // Configurações específicas do contexto de Orders
        modelBuilder.HasDefaultSchema("orders");
    }

    public string Schema => "orders";
}