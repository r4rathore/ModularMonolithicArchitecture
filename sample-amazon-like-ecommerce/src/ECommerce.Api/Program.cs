using ECommerce.BuildingBlocks;
using Modules.Catalog;
using Modules.Orders;
using Modules.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Module registrations (composition root)
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();
builder.Services.AddSingleton<IUsersModule, UsersModule>();
builder.Services.AddSingleton<ICatalogModule, CatalogModule>();
builder.Services.AddSingleton<IOrdersModule, OrdersModule>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/users", (CreateUserRequest request, IUsersModule users) =>
{
    try
    {
        var user = users.Create(request);
        return Results.Ok(user);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/users", (IUsersModule users) => Results.Ok(users.GetAll()));

app.MapGet("/api/catalog/products", (ICatalogModule catalog) => Results.Ok(catalog.GetProducts()));

app.MapPost("/api/orders", (CreateOrderRequest request, IOrdersModule orders) =>
{
    var result = orders.PlaceOrder(request);
    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.BadRequest(new { error = result.Error });
});

app.MapGet("/api/orders", (Guid? userId, IOrdersModule orders) => Results.Ok(orders.GetOrders(userId)));

app.MapGet("/api/events", (IEventBus eventBus) =>
{
    var events = eventBus.GetAll().Select(e => new
    {
        eventType = e.GetType().Name,
        occurredOnUtc = e.OccurredOnUtc
    });

    return Results.Ok(events);
});

app.Run();
