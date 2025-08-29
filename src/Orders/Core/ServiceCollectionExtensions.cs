using Microsoft.Extensions.DependencyInjection;
using SagaPattern.Orders.Common.Interfaces;
using SagaPattern.Orders.Core.Implementations;

namespace SagaPattern.Orders.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrdersServices(this IServiceCollection services)
    {
        // Registrar implementações dos serviços
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IInventoryService, InventoryService>();

        return services;
    }
}