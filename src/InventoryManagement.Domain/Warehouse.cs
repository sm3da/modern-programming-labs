namespace InventoryManagement.Domain;

public class Warehouse
{
    private readonly List<StockItem> _items = new();
    private readonly List<StockMovement> _movements = new();
    private readonly Action<string>? _logger;

    public event EventHandler<StockLevelChangedEventArgs>? StockLevelChanged;

    public Warehouse(Action<string>? logger = null)
    {
        _logger = logger;
    }

    public IReadOnlyList<StockItem> Items => _items.AsReadOnly();
    public IReadOnlyList<StockMovement> Movements => _movements.AsReadOnly();

    public void AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (_items.Any(x =>
            x.Product.Id == product.Id ||
            string.Equals(x.Product.SKU, product.SKU,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainRuleViolationException(
                "Product already exists.");
        }

        _items.Add(new StockItem(product));

        _logger?.Invoke($"Product added: {product.Name}");
    }

    public void ReceiveStock(int productId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var item = FindItem(productId);
        int oldQuantity = item.Quantity;

        item.Receive(quantity);

        _movements.Add(new StockMovement(
            item.Product, quantity, "Receipt"));

        _logger?.Invoke($"Received: {item.Product.Name}, {quantity}");

        StockLevelChanged?.Invoke(this,
            new StockLevelChangedEventArgs(
                item, oldQuantity, item.Quantity));
    }

    public void IssueStock(int productId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var item = FindItem(productId);
        int oldQuantity = item.Quantity;

        item.Issue(quantity);

        _movements.Add(new StockMovement(
            item.Product, quantity, "Issue"));

        _logger?.Invoke($"Issued: {item.Product.Name}, {quantity}");

        StockLevelChanged?.Invoke(this,
            new StockLevelChangedEventArgs(
                item, oldQuantity, item.Quantity));
    }

    private StockItem FindItem(int productId)
    {
        return _items.FirstOrDefault(x =>
            x.Product.Id == productId)
            ?? throw new InvalidOperationException(
                "Product not found.");
    }
}