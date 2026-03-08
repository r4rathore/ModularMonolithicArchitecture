using StreamingPlatform.BuildingBlocks.EventBus;
using StreamingPlatform.Modules.Users;
using StreamingPlatform.Modules.Subscriptions;
using StreamingPlatform.Modules.Orders;
using StreamingPlatform.Modules.Payments;
using StreamingPlatform.Modules.Transactions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddSubscriptionsModule(builder.Configuration);
builder.Services.AddOrdersModule(builder.Configuration);
builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddTransactionsModule(builder.Configuration);

var app = builder.Build();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.RegisterPaymentsEventHandlers();
    scope.ServiceProvider.RegisterTransactionsEventHandlers();
    scope.ServiceProvider.RegisterSubscriptionsEventHandlers();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
