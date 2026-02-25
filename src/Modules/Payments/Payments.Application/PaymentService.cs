using BuildingBlocks.Payments;

namespace Payments.Application;

public sealed class PaymentService : IPaymentService
{
    public Task<bool> ReserveAmountAsync(Guid orderId, decimal amount, CancellationToken cancellationToken = default)
    {
        // Placeholder for gateway integration and fraud checks.
        return Task.FromResult(amount > 0);
    }
}
