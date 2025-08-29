using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;

namespace OrderSagaExample.Core.Data;

public class ApplicationSagaDbContext : SagaDbContext
{
    public ApplicationSagaDbContext(DbContextOptions<ApplicationSagaDbContext> options) : base(options)
    {
    }

    protected override IEnumerable<ISagaClassMap> Configurations => [];
}