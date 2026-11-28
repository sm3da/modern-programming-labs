using InventoryManagement.Domain;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
Console.WriteLine();
Console.WriteLine("Lab 04 - Collections, Generics and LINQ");

var repository = TestData.Create();

var warehouses = repository.GetAll();

var stockItems = warehouses
    .SelectMany(w => w.Items)
    .ToList();

// 1. Products with quantity less than 5
Console.WriteLine("\n1. Low quantity products:");

var lowStock = stockItems.Where(x => x.Quantity < 5);

foreach (var item in lowStock)
    Console.WriteLine($"{item.Product.Name}: {item.Quantity}");

// 2. Top 5 products by quantity
Console.WriteLine("\n2. Top 5 products:");

var top5 = stockItems
    .OrderByDescending(x => x.Quantity)
    .Take(5);

foreach (var item in top5)
    Console.WriteLine($"{item.Product.Name}: {item.Quantity}");

// 3. Total quantity
var totalQuantity = stockItems.Sum(x => x.Quantity);

Console.WriteLine($"\n3. Total quantity: {totalQuantity}");

// 4. Total stock value
var totalValue = stockItems
    .Sum(x => x.Quantity * x.Product.Price);

Console.WriteLine($"\n4. Total stock value: {totalValue} UAH");

// 5. Products by zone
Console.WriteLine("\n5. Products by zone:");

var zones = stockItems
    .GroupBy(x => x.Product.Location?.Zone ?? "Unknown");

foreach (var zone in zones)
    Console.WriteLine($"Zone {zone.Key}: {zone.Count()} products");

// 6. All stock movements
Console.WriteLine("\n6. All stock movements:");

var allMovements = warehouses
    .SelectMany(w => w.Movements)
    .ToList();

foreach (var movement in allMovements)
    Console.WriteLine(
        $"{movement.Type}: {movement.Product.Name}, {movement.Quantity}");

// 7. Top 3 products by issue operations
Console.WriteLine("\n7. Top 3 products by issue operations:");

var topIssued = allMovements
    .Where(x => x.Type == "Issue")
    .GroupBy(x => x.Product.Id)
    .Select(g => new
    {
        Name = g.First().Product.Name,
        Count = g.Count()
    })
    .OrderByDescending(x => x.Count)
    .ThenBy(x => x.Name)
    .Take(3);

foreach (var item in topIssued)
    Console.WriteLine($"{item.Name}: {item.Count} operations");

// 8. Products never issued
Console.WriteLine("\n8. Products never issued:");

var neverIssued = stockItems.Where(item =>
    !allMovements.Any(m =>
        m.Product.Id == item.Product.Id &&
        m.Type == "Issue"));

foreach (var item in neverIssued)
    Console.WriteLine(item.Product.Name);

// 9. Out of stock check
bool hasOutOfStock = stockItems.Any(x => x.Quantity == 0);

Console.WriteLine($"\n9. Has out of stock: {hasOutOfStock}");

// 10. Dictionary SKU -> Quantity
Console.WriteLine("\n10. SKU dictionary:");

var stockDictionary = stockItems.ToDictionary(
    x => x.Product.SKU,
    x => x.Quantity);

foreach (var pair in stockDictionary)
    Console.WriteLine($"{pair.Key}: {pair.Value}");
    Console.WriteLine();
Console.WriteLine("Lab 05 - Delegates, Lambda and Events");

Action<string> logger = message =>
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

Func<StockItem, decimal> stockValue =
    item => item.Quantity * item.Product.Price;

Predicate<StockItem> isLowStock =
    item => item.Quantity <= 5;

var lab05Warehouse = new Warehouse(logger);
var notificationService = new LowStockNotificationService();
var auditService = new AuditService();

lab05Warehouse.StockLevelChanged += notificationService.Handle;
lab05Warehouse.StockLevelChanged += auditService.Handle;

var lab05Product = new Product(101, 500m)
{
    Name = "Mouse",
    SKU = "MOU-101",
    Location = new StorageLocation("A", 1, 1)
};

lab05Warehouse.AddProduct(lab05Product);
lab05Warehouse.ReceiveStock(101, 10);
lab05Warehouse.IssueStock(101, 6);

Console.WriteLine();

foreach (var item in lab05Warehouse.Items)
{
    Console.WriteLine($"Product: {item.Product.Name}");
    Console.WriteLine($"Quantity: {item.Quantity}");
    Console.WriteLine($"Stock value: {stockValue(item)} UAH");
    Console.WriteLine($"Low stock: {isLowStock(item)}");
}
Console.WriteLine();
Console.WriteLine("Extension methods:");

foreach (var item in lab05Warehouse.Items)
{
    Console.WriteLine($"Low stock: {item.IsLowStock()}");
    Console.WriteLine($"Summary: {item.GetSummary()}");
    Console.WriteLine($"Total value (C# 14): {item.TotalValue} UAH");
}
Console.WriteLine();
Console.WriteLine("Lab 06 - Validation and Exceptions");

var lab06Warehouse = new Warehouse();

var lab06Product = new Product(201, 1000m)
{
    Name = "Keyboard",
    SKU = "KEY-201"
};

int eventCount = 0;

lab06Warehouse.StockLevelChanged += (sender, e) =>
{
    eventCount++;
    Console.WriteLine(
        $"[EVENT] {e.OldQuantity} -> {e.NewQuantity}");
};

lab06Warehouse.AddProduct(lab06Product);

Console.WriteLine("\n1. Valid operation:");

lab06Warehouse.ReceiveStock(201, 10);

Console.WriteLine("\n2. Invalid operations:");

TestOperation("Empty SKU", () =>
{
    var invalidProduct = new Product(202, 500m)
    {
        Name = "Mouse",
        SKU = ""
    };
});

TestOperation("Negative quantity", () =>
    lab06Warehouse.ReceiveStock(201, -5));

TestOperation("Duplicate product", () =>
    lab06Warehouse.AddProduct(lab06Product));

TestOperation("Not enough stock", () =>
    lab06Warehouse.IssueStock(201, 100));

TestOperation("Zero quantity", () =>
    lab06Warehouse.IssueStock(201, 0));

Console.WriteLine("\n3. State validation:");

Console.WriteLine(
    $"Current quantity: {lab06Warehouse.Items[0].Quantity}");

Console.WriteLine($"Events count: {eventCount}");

Console.WriteLine(
    $"Movements count: {lab06Warehouse.Movements.Count}");

Console.WriteLine(
    $"Stock unchanged: {lab06Warehouse.Items[0].Quantity == 10}");

Console.WriteLine(
    $"No invalid events: {eventCount == 1}");

Console.WriteLine("\n4. TryParse:");

Console.Write("Enter quantity to issue: ");

if (int.TryParse(Console.ReadLine(), out int inputQuantity))
{
    TestOperation("User stock issue", () =>
        lab06Warehouse.IssueStock(201, inputQuantity));
}
else
{
    Console.WriteLine("Error: Enter a valid integer.");
}

Console.WriteLine(
    $"Final quantity: {lab06Warehouse.Items[0].Quantity}");

void TestOperation(string operation, Action action)
{
    Console.WriteLine($"\nOperation: {operation}");

    try
    {
        action();
        Console.WriteLine("Success");
    }
    catch (DomainRuleViolationException ex)
    {
        Console.WriteLine($"Domain error: {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Range error: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Argument error: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Operation error: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Operation finished.");
    }
}
Console.WriteLine();
Console.WriteLine("Lab 07 - JSON, Files and Configuration");

try
{
    string configFile = Path.Combine(
        AppContext.BaseDirectory, "appsettings.json");

    var config = new ConfigurationBuilder()
        .AddJsonFile(configFile, optional: false)
        .Build();

    string relativePath = config["Storage:FilePath"]
        ?? throw new InvalidOperationException(
            "Storage path is not configured.");

    bool writeIndented = bool.TryParse(
        config["Storage:WriteIndented"], out bool indent)
        && indent;

    string filePath = Path.Combine(
        AppContext.BaseDirectory, relativePath);

    var lab07Repository = TestData.Create();

    var reports = StockReportService.CreateReport(
        lab07Repository.GetAll());

    await StockReportService.SaveAsync(
        filePath, reports, writeIndented);

    Console.WriteLine("\n1. JSON export:");
    Console.WriteLine($"File saved: {filePath}");
    Console.WriteLine($"Records exported: {reports.Count}");
    Console.WriteLine($"WriteIndented: {writeIndented}");

    Console.WriteLine("\n2. JSON import:");

    var loadedReports = await StockReportService.LoadAsync(filePath);

    foreach (var report in loadedReports)
    {
        Console.WriteLine(
            $"{report.SKU} | {report.ProductName} | " +
            $"Zone: {report.Zone} | " +
            $"Quantity: {report.Quantity} | " +
            $"Value: {report.StockValue} UAH");
    }

    Console.WriteLine($"\nRecords loaded: {loadedReports.Count}");

    Console.WriteLine(
        $"Total stock value: {loadedReports.Sum(x => x.StockValue)} UAH");

    string testPath = Path.Combine(
        Path.GetDirectoryName(filePath)!,
        $"test-{Guid.NewGuid():N}.json");

    Console.WriteLine("\n3. Missing file test:");

    try
    {
        await StockReportService.LoadAsync(testPath);
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("Error: File not found.");
    }

    Console.WriteLine("\n4. Invalid JSON test:");

    try
    {
        await File.WriteAllTextAsync(testPath, "{ invalid json");

        await StockReportService.LoadAsync(testPath);
    }
    catch (JsonException)
    {
        Console.WriteLine("Error: Invalid JSON format.");
    }
    finally
    {
        if (File.Exists(testPath))
            File.Delete(testPath);
    }

    Console.WriteLine("\nLab 07 completed successfully.");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON error: {ex.Message}");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access error: {ex.Message}");
}
catch (InvalidDataException ex)
{
    Console.WriteLine($"Configuration error: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File error: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Configuration error: {ex.Message}");
}
Console.WriteLine();
Console.WriteLine("Lab 08 - Async Programming and HTTP");

try
{
    string lab08ConfigFile = Path.Combine(
        AppContext.BaseDirectory, "appsettings.json");

    var lab08Config = new ConfigurationBuilder()
        .AddJsonFile(lab08ConfigFile, optional: false)
        .Build();

    string baseUrl = lab08Config["ExternalApi:BaseUrl"]
        ?? throw new InvalidOperationException(
            "External API URL is not configured.");

    using var httpClient = new HttpClient
    {
        BaseAddress = new Uri(baseUrl)
    };

    var externalUserService = new ExternalUserService(httpClient);

    int[] userIds = { 1, 2, 3 };

    // 1. Concurrent requests
    Console.WriteLine("\n1. Concurrent requests:");
    Console.WriteLine("Loading external contacts...");

    using var concurrentCts = new CancellationTokenSource(
        TimeSpan.FromSeconds(15));

    var concurrentWatch = Stopwatch.StartNew();

    var contactTasks = userIds
        .Select(id => externalUserService.GetUserAsync(
            id, concurrentCts.Token))
        .ToArray();

    var contacts = await Task.WhenAll(contactTasks);

    concurrentWatch.Stop();

    Console.WriteLine($"Received: {contacts.Count(x => x != null)}");

    Console.WriteLine("\nWarehouse employee contacts:");

    foreach (var contact in contacts)
    {
        if (contact != null)
        {
            Console.WriteLine(
                $"{contact.Id} | {contact.Name} | {contact.Email}");
        }
    }

    // 2. Sequential requests
    Console.WriteLine("\n2. Sequential requests:");

    using var sequentialCts = new CancellationTokenSource(
        TimeSpan.FromSeconds(15));

    var sequentialWatch = Stopwatch.StartNew();

    foreach (int id in userIds)
    {
        await externalUserService.GetUserAsync(
            id, sequentialCts.Token);
    }

    sequentialWatch.Stop();

    Console.WriteLine(
        $"Concurrent: {concurrentWatch.ElapsedMilliseconds} ms");

    Console.WriteLine(
        $"Sequential: {sequentialWatch.ElapsedMilliseconds} ms");

    // 3. Cancellation test
    Console.WriteLine("\n3. Cancellation test:");

    using var cancelledCts = new CancellationTokenSource();

    cancelledCts.Cancel();

    try
    {
        await externalUserService.GetUserAsync(
            1, cancelledCts.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Request cancelled successfully.");
    }

    // 4. HTTP error test
    Console.WriteLine("\n4. HTTP error test:");

    using var errorCts = new CancellationTokenSource(
        TimeSpan.FromSeconds(15));

    try
    {
        await externalUserService.GetUserAsync(
            999999, errorCts.Token);

        Console.WriteLine("Unexpected successful response.");
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"HTTP error: {ex.StatusCode}");
    }

    Console.WriteLine("\nLab 08 completed successfully.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request cancelled or timed out.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Network error: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON error: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File error: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Configuration error: {ex.Message}");
}
Console.WriteLine();
Console.WriteLine("Lab 10 - SOLID, DI and Logging");

// 1. Console notification
Console.WriteLine("\n1. Console notification:");

using var consoleProvider = CreateLab10Provider(false);

var consoleStockService = consoleProvider
    .GetRequiredService<StockApplicationService>();

consoleStockService.IssueStock(301, 3);

// 2. In-memory notification
Console.WriteLine("\n2. In-memory notification:");

using var memoryProvider = CreateLab10Provider(true);

var memoryStockService = memoryProvider
    .GetRequiredService<StockApplicationService>();

memoryStockService.IssueStock(301, 4);

var memoryNotifier = (InMemoryStockNotifier)memoryProvider
    .GetRequiredService<IStockNotifier>();

foreach (var message in memoryNotifier.Messages)
{
    Console.WriteLine($"[MEMORY] {message}");
}

Console.WriteLine(
    $"Saved notifications: {memoryNotifier.Messages.Count}");
Console.WriteLine("\n3. Invalid stock issue:");

try
{
    memoryStockService.IssueStock(301, 100);
}
catch (DomainRuleViolationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

var finalStock = memoryProvider
    .GetRequiredService<Warehouse>();

Console.WriteLine(
    $"Remaining quantity: {finalStock.Items[0].Quantity}");

Console.WriteLine(
    $"Saved notifications: {memoryNotifier.Messages.Count}");

Console.WriteLine("\nLab 10 completed successfully.");
ServiceProvider CreateLab10Provider(bool useMemory)
{
    var services = new ServiceCollection();

    services.AddSingleton<Warehouse>(_ =>
    {
        var stock = new Warehouse();

        var product = new Product(301, 500m)
        {
            Name = "Mouse",
            SKU = "MOU-301"
        };

        stock.AddProduct(product);
        stock.ReceiveStock(301, 10);

        return stock;
    });

    if (useMemory)
    {
        services.AddSingleton<IStockNotifier,
            InMemoryStockNotifier>();
    }
    else
    {
        services.AddSingleton<IStockNotifier,
            ConsoleStockNotifier>();
    }

    services.AddTransient<StockApplicationService>();

    services.AddLogging(logging =>
    {
        logging.AddSimpleConsole(options =>
        {
            options.SingleLine = true;
            options.TimestampFormat = "HH:mm:ss ";
        });

        logging.SetMinimumLevel(LogLevel.Information);
    });

    return services.BuildServiceProvider();
}