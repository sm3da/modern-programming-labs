namespace InventoryManagement.Domain;

public class StockMovement
{
    public Product Product { get; }
    public int Quantity { get; }
    public string Type { get; }
    public DateTime Date { get; }

    public StockMovement(Product product, int quantity, string type)
    {
        if (quantity <= 0)
            throw new ArgumentException("Invalid quantity");

        Product = product;
        Quantity = quantity;
        Type = type;
        Date = DateTime.Now;
    }
}