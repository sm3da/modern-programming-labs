namespace InventoryManagement.Domain;

public class Product
{
    public int Id { get; }

    public required string Name { get; init; }

    public required string SKU { get; init; }

    public string? Description { get; init; }

    public StorageLocation? Location { get; init; }

    public decimal Price { get; }

    public Product(int id, decimal price)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid ID");

        if (price <= 0)
            throw new ArgumentException("Invalid price");

        Id = id;
        Price = price;
    }
}