using Microsoft.Extensions.DependencyInjection;
using OrderSagaExample.Core.Implementations;
using OrderSagaExample.Common;

namespace OrderSagaExample.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IEmailService, FakeEmailService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
