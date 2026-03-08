using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StreamingPlatform.BuildingBlocks.EventBus;
using StreamingPlatform.BuildingBlocks.Events;

namespace StreamingPlatform.Modules.Orders;

public interface IOrdersModuleApi
{
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
}

public sealed record CreateOrderRequest(Guid UserId, Guid PlanId, decimal Amount);
public sealed record OrderDto(Guid OrderId, Guid UserId, Guid PlanId, decimal Amount, string Status);

public static class OrdersModule
{
    public static IServiceCollection AddOrdersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OrdersDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("OrdersSql")));
        services.AddSingleton<IOrdersModuleApi, OrdersModuleApi>();
        return services;
    }
}

public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options);

internal sealed class OrdersModuleApi(IEventBus eventBus) : IOrdersModuleApi
{
    private static readonly Dictionary<Guid, OrderDto> Orders = new();

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var order = new OrderDto(Guid.NewGuid(), request.UserId, request.PlanId, request.Amount, "Created");
        Orders[order.OrderId] = order;
        await eventBus.PublishAsync(new OrderCreatedEvent(order.OrderId, order.UserId, order.PlanId, order.Amount), ct);
        return order;
    }
}

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrdersModuleApi ordersModuleApi) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
        => Ok(await ordersModuleApi.CreateOrderAsync(request, ct));
}
