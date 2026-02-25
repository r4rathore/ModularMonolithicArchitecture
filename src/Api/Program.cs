using BuildingBlocks.Application;
using BuildingBlocks.Contracts;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Payments;
using Orders.Application;
using Orders.Infrastructure;
using Payments.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IPaymentService, PaymentService>();
builder.Services.AddScoped<PlaceOrderCommandHandler>();
builder.Services.AddScoped<OrderPlacedEventHandler>();
builder.Services.AddHostedService<NotificationsWorker>();

var app = builder.Build();

await SubscribeToEventsAsync(app.Services);

app.MapPost("/api/orders", async (PlaceOrderRequest request, PlaceOrderCommandHandler handler, CancellationToken ct) =>
{
    var orderId = await handler.Handle(new PlaceOrderCommand(request.CustomerId, request.TotalAmount), ct);
    return Results.Ok(new { OrderId = orderId });
});

app.Run();

static async Task SubscribeToEventsAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
    var paymentHandler = scope.ServiceProvider.GetRequiredService<OrderPlacedEventHandler>();

    await eventBus.SubscribeAsync<OrderPlacedEvent>((evt, ct) => paymentHandler.HandleAsync(evt, ct));
}

public sealed record PlaceOrderRequest(Guid CustomerId, decimal TotalAmount);

public sealed class NotificationsWorker : BackgroundService
{
    private readonly ILogger<NotificationsWorker> _logger;

    public NotificationsWorker(ILogger<NotificationsWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Notifications worker heartbeat at {Timestamp}", DateTimeOffset.UtcNow);
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
