namespace SagaPattern.Orders.Common.Interfaces;

public interface IInventoryService
{
    Task<bool> CheckAvailabilityAsync(List<int> productIds, CancellationToken cancellationToken);
    Task<bool> ReserveItemsAsync(List<int> productIds, CancellationToken cancellationToken);
    Task ReleaseReservationAsync(List<int> productIds, CancellationToken cancellationToken);
    Task ReleaseInventoryAsync(List<int> productIds);
}