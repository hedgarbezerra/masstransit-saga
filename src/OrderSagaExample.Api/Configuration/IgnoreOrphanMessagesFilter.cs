using MassTransit;

namespace OrderSagaExample.Api.Configuration;

public class IgnoreOrphanMessagesFilter<T> : IFilter<ConsumeContext<T>>
    where T : class
{
    public void Probe(ProbeContext context)
    {
        context.CreateFilterScope("ignore-orphan-messages");
    }

    public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
    {
        try
        {
            await next.Send(context);
        }
        catch (SagaException ex) when (ex.Message.Contains("not found") || ex.Message.Contains("correlation"))
        {
            // Log da mensagem órfã mas não falha o processamento
            Console.WriteLine($"Mensagem órfã ignorada: {typeof(T).Name} - {context.CorrelationId} - {ex.Message}");
            
            // Não re-lançar a exceção - efetivamente ignora a mensagem
            return;
        }
        catch (ArgumentException ex) when (ex.Message.Contains("Instance not found"))
        {
            // Instância de saga não encontrada - ignorar
            Console.WriteLine($"Instância de saga não encontrada, ignorando mensagem: {typeof(T).Name} - {context.CorrelationId}");
            
            return;
        }
    }
}

public static class IgnoreOrphanMessagesFilterExtensions
{
    public static void UseIgnoreOrphanMessages<T>(this IPipeConfigurator<ConsumeContext<T>> configurator)
        where T : class
    {
        configurator.UseFilter(new IgnoreOrphanMessagesFilter<T>());
    }
}
