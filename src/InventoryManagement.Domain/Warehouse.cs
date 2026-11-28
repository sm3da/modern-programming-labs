namespace InventoryManagement.Domain;

public class Warehouse
{
    private readonly List<StockItem> _items = new();
    private readonly List<StockMovement> _movements = new();
    private readonly Action<string>? _logger;

    public Warehouse(Action<string>? logger = null)
    {
        _logger = logger;
    }

    public IReadOnlyList<StockItem> Items => _items.AsReadOnly();
    public IReadOnlyList<StockMovement> Movements => _movements.AsReadOnly();

    public void AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (_items.Any(x => x.Product.Id == product.Id))
            throw new InvalidOperationException("Product already exists");

        _items.Add(new StockItem(product));

        _logger?.Invoke($"Product added: {product.Name}");
    }

    public void ReceiveStock(int productId, int quantity)
    {
        var item = FindItem(productId);

        item.Receive(quantity);

        _movements.Add(new StockMovement(
            item.Product, quantity, "Receipt"));

        _logger?.Invoke($"Received: {item.Product.Name}, {quantity}");
    }

    public void IssueStock(int productId, int quantity)
    {
        var item = FindItem(productId);

        item.Issue(quantity);

        _movements.Add(new StockMovement(
            item.Product, quantity, "Issue"));

        _logger?.Invoke($"Issued: {item.Product.Name}, {quantity}");
    }

    private StockItem FindItem(int productId)
    {
        return _items.FirstOrDefault(x => x.Product.Id == productId)
            ?? throw new InvalidOperationException("Product not found");
    }
}