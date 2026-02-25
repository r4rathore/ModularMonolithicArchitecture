namespace BuildingBlocks.Payments;

public interface IPaymentService
{
    Task<bool> ReserveAmountAsync(Guid orderId, decimal amount, CancellationToken cancellationToken = default);
}
