using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;

namespace SagaPattern.Shared.Common.Interfaces;

public interface ISagaConfiguration
{
    /// <summary>
    ///     Nome do contexto para identificação
    /// </summary>
    string ContextName { get; }

    /// <summary>
    ///     Configura o ModelBuilder para as entidades de saga deste contexto
    /// </summary>
    void Configure(ModelBuilder modelBuilder);

    /// <summary>
    ///     Retorna os mapeamentos de saga para este contexto
    /// </summary>
    IEnumerable<ISagaClassMap> GetSagaMappings();
}