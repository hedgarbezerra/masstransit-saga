using Microsoft.Extensions.Logging;
using OrderSagaExample.Common;

namespace OrderSagaExample.Core.Implementations;

public class PaymentService : IPaymentService
{
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(ILogger<PaymentService> logger)
    {
        _logger = logger;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(int customerId, decimal amount, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processando pagamento para cliente {CustomerId}, valor: {Amount:C}", customerId, amount);
        
        // Simular processamento de pagamento
        await Task.Delay(1000, cancellationToken);
        
        // Simular falha se valor >= 10000
        if (amount >= 10000)
        {
            _logger.LogWarning("Falha no pagamento - valor muito alto: {Amount:C}", amount);
            return new PaymentResult
            {
                IsSuccess = false,
                ErrorMessage = "Valor muito alto para processamento"
            };
        }
        
        // Simular falha se cliente ID 666
        if (customerId == 666)
        {
            _logger.LogWarning("Falha no pagamento - cliente com restrição: {CustomerId}", customerId);
            return new PaymentResult
            {
                IsSuccess = false,
                ErrorMessage = "Cliente com restrição de crédito"
            };
        }
        
        var transactionId = $"TXN_{DateTime.UtcNow:yyyyMMddHHmmss}_{Random.Shared.Next(1000, 9999)}";
        
        _logger.LogInformation("Pagamento processado com sucesso. TransactionId: {TransactionId}", transactionId);
        
        return new PaymentResult
        {
            IsSuccess = true,
            TransactionId = transactionId
        };
    }

    public async Task RefundPaymentAsync(int customerId, decimal amount, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processando estorno para cliente {CustomerId}, valor: {Amount:C}", customerId, amount);
        
        // Simular processamento de estorno
        await Task.Delay(500, cancellationToken);
        
        _logger.LogInformation("Estorno processado com sucesso");
    }

    public async Task RefundPaymentAsync(string transactionId, decimal amount)
    {
        _logger.LogInformation("Processando estorno para transação {TransactionId}, valor: {Amount:C}", transactionId, amount);
        
        // Simular processamento de estorno por transactionId
        await Task.Delay(400);
        
        _logger.LogInformation("Estorno processado com sucesso para transação: {TransactionId}", transactionId);
    }
}