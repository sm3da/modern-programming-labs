namespace InventoryManagement.Domain;

public class StockItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }

    public StockItem(Product product)
    {
        Product = product;
        Quantity = 0;
    }

    internal void Receive(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Invalid quantity");

        Quantity = checked(Quantity + quantity);
    }

    internal void Issue(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Invalid quantity");

        if (quantity > Quantity)
            throw new InvalidOperationException("Not enough stock");

        Quantity -= quantity;
    }
}