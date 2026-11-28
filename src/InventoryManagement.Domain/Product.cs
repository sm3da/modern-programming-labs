namespace InventoryManagement.Domain;

public class Product
{
    private string _name = string.Empty;
    private string _sku = string.Empty;

    public int Id { get; }

    public required string Name
    {
        get => _name;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Product name cannot be empty.");

            _name = value;
        }
    }

    public required string SKU
    {
        get => _sku;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("SKU cannot be empty.");

            _sku = value;
        }
    }

    public string? Description { get; init; }

    public StorageLocation? Location { get; init; }

    public decimal Price { get; }

    public Product(int id, decimal price)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(id), "ID must be greater than zero.");

        if (price <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(price), "Price must be greater than zero.");

        Id = id;
        Price = price;
    }
}