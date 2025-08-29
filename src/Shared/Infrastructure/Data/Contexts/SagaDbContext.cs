using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using MassTransitSagaDbContext = MassTransit.EntityFrameworkCoreIntegration.SagaDbContext;

namespace SagaPattern.Shared.Infrastructure.Data.Contexts;

public class SagaDbContext : MassTransitSagaDbContext
{
    public SagaDbContext(DbContextOptions<SagaDbContext> options) : base(options)
    {
    }

    protected override IEnumerable<ISagaClassMap> Configurations => [];

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Define o schema padrão para todas as tabelas
        modelBuilder.HasDefaultSchema("saga");
    }
}