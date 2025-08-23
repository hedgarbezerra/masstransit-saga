using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using OrderSagaExample.Core.Sagas;
using OrderSagaExample.Core.Data.Mappings;

namespace OrderSagaExample.Core.Data;

public class ApplicationSagaDbContext : SagaDbContext
{
    public DbSet<OrderState> OrderStates { get; set; } = null!;
    public DbSet<OfferState> OfferStates { get; set; } = null!;
    public DbSet<UserRegistrationState> UserRegistrationStates { get; set; } = null!;

    public ApplicationSagaDbContext(DbContextOptions<ApplicationSagaDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Define o schema padrão para todas as tabelas
        modelBuilder.HasDefaultSchema("saga");
    }

    protected override IEnumerable<ISagaClassMap> Configurations =>
    [
        new OrderStateMap(),
        new OfferStateMap(),
        new UserRegistrationStateMap()
    ];
}