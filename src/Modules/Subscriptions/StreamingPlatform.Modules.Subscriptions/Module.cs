using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StreamingPlatform.BuildingBlocks.EventBus;
using StreamingPlatform.BuildingBlocks.Events;
using StreamingPlatform.Modules.Orders;
using StreamingPlatform.Modules.Users;

namespace StreamingPlatform.Modules.Subscriptions;

public sealed record SubscribeRequest(Guid UserId, Guid PlanId, decimal Price);
public sealed record SubscriptionDto(Guid SubscriptionId, Guid UserId, Guid PlanId, string Status);

public static class SubscriptionsModule
{
    public static IServiceCollection AddSubscriptionsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SubscriptionsDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("SubscriptionsSql")));
        services.AddSingleton<ISubscriptionApplicationService, SubscriptionApplicationService>();
        services.AddSingleton<SubscriptionPaymentHandler>();
        return services;
    }

    public static IServiceProvider RegisterSubscriptionsEventHandlers(this IServiceProvider provider)
    {
        var bus = provider.GetRequiredService<IEventBus>();
        var handler = provider.GetRequiredService<SubscriptionPaymentHandler>();
        bus.Subscribe<PaymentProcessedEvent>(handler.HandleAsync);
        return provider;
    }
}

public sealed class SubscriptionsDbContext(DbContextOptions<SubscriptionsDbContext> options) : DbContext(options);

public interface ISubscriptionApplicationService
{
    Task<object> SubscribeAsync(SubscribeRequest request, CancellationToken ct = default);
}

internal sealed class SubscriptionApplicationService(IUserModuleApi users, IOrdersModuleApi orders) : ISubscriptionApplicationService
{
    public async Task<object> SubscribeAsync(SubscribeRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(request.UserId, ct);
        if (user is null) return new { Error = "User not found" };

        var order = await orders.CreateOrderAsync(new CreateOrderRequest(request.UserId, request.PlanId, request.Price), ct);
        return new { Message = "Order placed for subscription activation", order.OrderId };
    }
}

internal sealed class SubscriptionPaymentHandler(IEventBus bus)
{
    private static readonly Dictionary<Guid, SubscriptionDto> Active = new();

    public async Task HandleAsync(PaymentProcessedEvent integrationEvent, CancellationToken ct)
    {
        if (!integrationEvent.Successful) return;

        var subscription = new SubscriptionDto(Guid.NewGuid(), integrationEvent.UserId, integrationEvent.PlanId, "Active");
        Active[subscription.SubscriptionId] = subscription;
        await bus.PublishAsync(new SubscriptionActivatedEvent(subscription.SubscriptionId, subscription.UserId, subscription.PlanId), ct);
    }
}

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(ISubscriptionApplicationService service) : ControllerBase
{
    [HttpPost("subscribe")]
    public async Task<ActionResult<object>> Subscribe([FromBody] SubscribeRequest request, CancellationToken ct)
        => Ok(await service.SubscribeAsync(request, ct));
}
