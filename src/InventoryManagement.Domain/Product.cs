namespace InventoryManagement.Domain;

public class Product
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(int id, string name, decimal price)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid ID");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Invalid name");

        if (price <= 0)
            throw new ArgumentException("Invalid price");

        Id = id;
        Name = name;
        Price = price;
    }
}