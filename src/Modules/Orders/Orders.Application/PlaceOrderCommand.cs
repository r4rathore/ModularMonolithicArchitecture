using BuildingBlocks.Application;

namespace Orders.Application;

public sealed record PlaceOrderCommand(Guid CustomerId, decimal TotalAmount) : ICommand<Guid>;
