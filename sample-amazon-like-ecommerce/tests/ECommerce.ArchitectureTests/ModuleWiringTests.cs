using ECommerce.BuildingBlocks;
using Modules.Catalog;
using Modules.Orders;
using Modules.Users;

namespace ECommerce.ArchitectureTests;

public class ModuleWiringTests
{
    [Fact]
    public void Orders_Module_Should_Place_Order_When_User_And_Product_Are_Valid()
    {
        var users = new UsersModule();
        var catalog = new CatalogModule();
        var eventBus = new InMemoryEventBus();
        var orders = new OrdersModule(users, catalog, eventBus);

        var user = users.Create(new CreateUserRequest("Alice", "alice@example.com"));

        var result = orders.PlaceOrder(new CreateOrderRequest(
            user.Id,
            new List<CreateOrderItemRequest> { new("P-100", 1) }));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(eventBus.GetAll());
    }
}
