namespace Modules.Catalog;

public sealed record Product(string Id, string Title, string Category, decimal Price, int Stock);

public interface ICatalogModule
{
    IReadOnlyCollection<Product> GetProducts();
    Product? GetProduct(string productId);
    bool TryReserveStock(string productId, int quantity, out string error);
}

public sealed class CatalogModule : ICatalogModule
{
    private readonly Dictionary<string, Product> _products = new(StringComparer.OrdinalIgnoreCase)
    {
        ["P-100"] = new("P-100", "Noise Cancelling Headphones", "Electronics", 199m, 30),
        ["P-200"] = new("P-200", "Mechanical Keyboard", "Electronics", 89m, 50),
        ["P-300"] = new("P-300", "Running Shoes", "Fashion", 120m, 20)
    };

    public IReadOnlyCollection<Product> GetProducts() => _products.Values.ToList().AsReadOnly();

    public Product? GetProduct(string productId) => _products.TryGetValue(productId, out var product) ? product : null;

    public bool TryReserveStock(string productId, int quantity, out string error)
    {
        error = string.Empty;

        if (quantity <= 0)
        {
            error = "Quantity must be greater than zero.";
            return false;
        }

        if (!_products.TryGetValue(productId, out var product))
        {
            error = $"Product '{productId}' was not found.";
            return false;
        }

        if (product.Stock < quantity)
        {
            error = $"Insufficient stock for product '{productId}'.";
            return false;
        }

        _products[productId] = product with { Stock = product.Stock - quantity };
        return true;
    }
}
