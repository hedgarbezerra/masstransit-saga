using Microsoft.Extensions.Logging;
using OrderSagaExample.Common;

namespace OrderSagaExample.Core.Implementations;

public class InventoryService : IInventoryService
{
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(ILogger<InventoryService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> CheckAvailabilityAsync(List<int> productIds, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Verificando disponibilidade dos produtos: {ProductIds}", string.Join(", ", productIds));
        
        // Simular verificação de estoque
        await Task.Delay(500, cancellationToken);
        
        // Para demonstração, simular falha se produto ID 999 estiver na lista
        var isAvailable = !productIds.Contains(999);
        
        _logger.LogInformation("Produtos disponíveis: {IsAvailable}", isAvailable);
        return isAvailable;
    }

    public async Task<bool> ReserveItemsAsync(List<int> productIds, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Reservando produtos: {ProductIds}", string.Join(", ", productIds));
        
        // Simular reserva
        await Task.Delay(300, cancellationToken);
        
        // Simular falha se produto ID 999 estiver na lista
        var success = !productIds.Contains(999);
        
        if (success)
        {
            _logger.LogInformation("Produtos reservados com sucesso");
        }
        else
        {
            _logger.LogWarning("Falha ao reservar produtos - estoque insuficiente");
        }
        
        return success;
    }

    public async Task ReleaseReservationAsync(List<int> productIds, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Liberando reserva dos produtos: {ProductIds}", string.Join(", ", productIds));
        
        // Simular liberação de reserva
        await Task.Delay(200, cancellationToken);
        
        _logger.LogInformation("Reserva liberada com sucesso");
    }

    public async Task ReleaseInventoryAsync(List<int> productIds)
    {
        _logger.LogInformation("Liberando inventário dos produtos: {ProductIds}", string.Join(", ", productIds));
        
        // Simular liberação de inventário (estorno de reserva)
        await Task.Delay(300);
        
        _logger.LogInformation("Inventário liberado com sucesso");
    }
}