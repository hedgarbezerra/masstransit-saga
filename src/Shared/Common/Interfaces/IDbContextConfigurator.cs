using Microsoft.EntityFrameworkCore;

namespace SagaPattern.Shared.Common.Interfaces;

public interface IDbContextConfigurator
{
    string Schema { get; }
    void Configure(ModelBuilder modelBuilder);
}