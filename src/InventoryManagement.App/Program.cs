using InventoryManagement.Domain;

Console.WriteLine("Inventory Management");
Console.WriteLine("Lab 02 - OOP");
Console.WriteLine();

var warehouse = new Warehouse();

var product1 = new Product(1, 25000m)
{
    Name = "Laptop",
    SKU = "LAP-001",
    Description = "Office laptop",
    Location = new StorageLocation("A", 1, 2)
};

var product2 = new Product(2, 500m)
{
    Name = "Mouse",
    SKU = "MOU-002",
    Description = null,
    Location = new StorageLocation("B", 2, 3)
};

warehouse.AddProduct(product1);
warehouse.AddProduct(product2);

IStockOperation receipt = new ReceiptOperation();
IStockOperation issue = new IssueOperation();

receipt.Execute(warehouse, 1, 10);
receipt.Execute(warehouse, 2, 30);

issue.Execute(warehouse, 1, 3);
issue.Execute(warehouse, 2, 5);

Console.WriteLine("Current stock:");

foreach (var item in warehouse.Items)
{
    Console.WriteLine($"{item.Product.Name}: {item.Quantity}");
}

Console.WriteLine();
Console.WriteLine("Stock movements:");

foreach (var movement in warehouse.Movements)
{
    Console.WriteLine($"{movement.Type}: {movement.Product.Name}, {movement.Quantity}");
}

Console.WriteLine();
Console.WriteLine("Validation tests:");

try
{
    warehouse.IssueStock(1, 100);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    warehouse.AddProduct(product1);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    warehouse.ReceiveStock(1, -5);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
Console.WriteLine();
Console.WriteLine("Lab 03 - Modern C#");

var product3 = new Product(3, 1200m)
{
    Name = "Keyboard",
    SKU = "KEY-003",
    Location = new StorageLocation("A", 2, 1)
};

var product4 = new Product(4, 8000m)
{
    Name = "Monitor",
    SKU = "MON-004",
    Location = new StorageLocation("C", 1, 1)
};

warehouse.AddProduct(product3);
warehouse.AddProduct(product4);

warehouse.IssueStock(1, 4);
warehouse.ReceiveStock(4, 120);

Console.WriteLine();
Console.WriteLine("Stock statuses:");

foreach (var item in warehouse.Items)
{
    Console.WriteLine(
        $"{item.Product.Name}: {item.Quantity} - " +
        item.GetStockStatusDescription());

    Console.WriteLine($"SKU: {item.Product.SKU}");
    Console.WriteLine($"Description: {item.Product.Description ?? "Not specified"}");
    Console.WriteLine($"Location: {item.Product.Location}");
    Console.WriteLine();
}

var location1 = new StorageLocation("A", 1, 2);
var location2 = new StorageLocation("A", 1, 2);

Console.WriteLine($"Record equality: {location1 == location2}");