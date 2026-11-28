namespace InventoryManagement.Domain;

public class StockMovement
{
    public Product Product { get; }
    public int Quantity { get; }
    public string Type { get; }
    public DateTime Date { get; }

    public StockMovement(Product product, int quantity, string type)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");

        if (type != "Receipt" && type != "Issue")
            throw new ArgumentException(
                "Invalid stock movement type.", nameof(type));

        Product = product;
        Quantity = quantity;
        Type = type;
        Date = DateTime.Now;
    }
}