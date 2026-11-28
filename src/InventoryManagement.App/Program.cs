using InventoryManagement.Domain;

Console.WriteLine("Inventory Management");
Console.WriteLine("Lab 02 - OOP");
Console.WriteLine();

var warehouse = new Warehouse();

var product1 = new Product(1, "Laptop", 25000m);
var product2 = new Product(2, "Mouse", 500m);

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