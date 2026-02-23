using ECommerce.BuildingBlocks;
using Modules.Catalog;
using Modules.Users;

namespace Modules.Orders;

public sealed record CreateOrderItemRequest(string ProductId, int Quantity);
public sealed record CreateOrderRequest(Guid UserId, IReadOnlyCollection<CreateOrderItemRequest> Items);
public sealed record OrderItem(string ProductId, int Quantity, decimal UnitPrice);
public sealed record Order(Guid Id, Guid UserId, IReadOnlyCollection<OrderItem> Items, decimal TotalAmount, string Status);

public sealed record OrderPlacedEvent(Guid OrderId, Guid UserId, decimal TotalAmount) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public interface IOrdersModule
{
    Result<Order> PlaceOrder(CreateOrderRequest request);
    IReadOnlyCollection<Order> GetOrders(Guid? userId = null);
}

public sealed class OrdersModule : IOrdersModule
{
    private readonly IUsersModule _usersModule;
    private readonly ICatalogModule _catalogModule;
    private readonly IEventBus _eventBus;
    private readonly Dictionary<Guid, Order> _orders = new();

    public OrdersModule(IUsersModule usersModule, ICatalogModule catalogModule, IEventBus eventBus)
    {
        _usersModule = usersModule;
        _catalogModule = catalogModule;
        _eventBus = eventBus;
    }

    public Result<Order> PlaceOrder(CreateOrderRequest request)
    {
        if (_usersModule.GetById(request.UserId) is null)
            return Result<Order>.Failure("User does not exist.");

        if (request.Items is null || request.Items.Count == 0)
            return Result<Order>.Failure("At least one order item is required.");

        var orderItems = new List<OrderItem>();
        decimal total = 0;

        foreach (var item in request.Items)
        {
            var product = _catalogModule.GetProduct(item.ProductId);
            if (product is null)
                return Result<Order>.Failure($"Product '{item.ProductId}' does not exist.");

            if (!_catalogModule.TryReserveStock(item.ProductId, item.Quantity, out var error))
                return Result<Order>.Failure(error);

            orderItems.Add(new OrderItem(item.ProductId, item.Quantity, product.Price));
            total += product.Price * item.Quantity;
        }

        var order = new Order(Guid.NewGuid(), request.UserId, orderItems.AsReadOnly(), total, "PLACED");
        _orders[order.Id] = order;

        _eventBus.Publish(new OrderPlacedEvent(order.Id, order.UserId, order.TotalAmount));

        return Result<Order>.Success(order);
    }

    public IReadOnlyCollection<Order> GetOrders(Guid? userId = null)
    {
        var orders = _orders.Values.AsEnumerable();

        if (userId.HasValue)
            orders = orders.Where(o => o.UserId == userId.Value);

        return orders.ToList().AsReadOnly();
    }
}
