using BuildingBlocks.Application;
using BuildingBlocks.Contracts;
using BuildingBlocks.Payments;
using Orders.Domain;

namespace Orders.Application;

public sealed class PlaceOrderCommandHandler : ICommandHandler<PlaceOrderCommand, Guid>
{
    private readonly IOrderRepository _orders;
    private readonly IEventBus _eventBus;
    private readonly IPaymentService _paymentService;

    public PlaceOrderCommandHandler(IOrderRepository orders, IEventBus eventBus, IPaymentService paymentService)
    {
        _orders = orders;
        _eventBus = eventBus;
        _paymentService = paymentService;
    }

    public async Task<Guid> Handle(PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        var order = Order.Create(command.CustomerId, command.TotalAmount);

        var paymentReserved = await _paymentService.ReserveAmountAsync(order.Id, order.TotalAmount, cancellationToken);
        if (!paymentReserved)
            throw new InvalidOperationException("Payment reservation failed.");

        await _orders.AddAsync(order, cancellationToken);

        await _eventBus.PublishAsync(
            new OrderPlacedEvent(order.Id, order.CustomerId, order.TotalAmount, DateTime.UtcNow),
            cancellationToken);

        order.ClearDomainEvents();
        return order.Id;
    }
}
