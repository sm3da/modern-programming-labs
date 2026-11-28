namespace InventoryManagement.Domain;

public class StockItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }

    public StockStatus Status => Quantity switch
    {
        0 => StockStatus.OutOfStock,
        <= 5 => StockStatus.LowStock,
        <= 100 => StockStatus.Normal,
        _ => StockStatus.Overstock
    };

    public StockItem(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        Product = product;
        Quantity = 0;
    }

    internal void Receive(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");

        Quantity = checked(Quantity + quantity);
    }

    internal void Issue(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");

        if (quantity > Quantity)
            throw new InvalidOperationException(
                "Not enough stock.");

        Quantity -= quantity;
    }

    public string GetStockStatusDescription()
    {
        return Status switch
        {
            StockStatus.OutOfStock => "Out of stock",
            StockStatus.LowStock => "Low stock",
            StockStatus.Normal => "Normal stock",
            StockStatus.Overstock => "Overstock",
            _ => "Unknown"
        };
    }
}