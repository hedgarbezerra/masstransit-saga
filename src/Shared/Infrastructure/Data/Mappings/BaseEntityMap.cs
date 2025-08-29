using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SagaPattern.Shared.Infrastructure.Data.Mappings;

public abstract class BaseEntityMap<T> : IEntityTypeConfiguration<T> where T : class
{
    protected abstract string TableName { get; }
    protected abstract string Schema { get; }

    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(TableName, Schema);
        ConfigureDefaultProperties(builder);
    }

    protected virtual void ConfigureDefaultProperties(EntityTypeBuilder<T> builder)
    {
        // Configurações padrão que se aplicam a todas as entidades
        // Pode ser sobrescrito nas classes filhas
    }
}