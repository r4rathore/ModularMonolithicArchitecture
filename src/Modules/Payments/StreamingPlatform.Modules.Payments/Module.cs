using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StreamingPlatform.BuildingBlocks.EventBus;
using StreamingPlatform.BuildingBlocks.Events;

namespace StreamingPlatform.Modules.Payments;

public static class PaymentsModule
{
    public static IServiceCollection AddPaymentsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PaymentsDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("PaymentsSql")));
        services.AddSingleton<PaymentEventHandler>();
        return services;
    }

    public static IServiceProvider RegisterPaymentsEventHandlers(this IServiceProvider provider)
    {
        var bus = provider.GetRequiredService<IEventBus>();
        var handler = provider.GetRequiredService<PaymentEventHandler>();
        bus.Subscribe<OrderCreatedEvent>(handler.HandleAsync);
        return provider;
    }
}

public sealed class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : DbContext(options);

internal sealed class PaymentEventHandler(IEventBus eventBus)
{
    public Task HandleAsync(OrderCreatedEvent integrationEvent, CancellationToken ct)
    {
        var paymentId = Guid.NewGuid();
        return eventBus.PublishAsync(
            new PaymentProcessedEvent(paymentId, integrationEvent.OrderId, integrationEvent.UserId, integrationEvent.PlanId, integrationEvent.Amount, true),
            ct);
    }
}
