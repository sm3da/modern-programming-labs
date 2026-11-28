using System.Text.Json;
using InventoryManagement.Domain;

public static class StockReportService
{
    public static List<StockReport> CreateReport(
        IEnumerable<Warehouse> warehouses)
    {
        return warehouses
            .SelectMany(w => w.Items)
            .Select(item => new StockReport(
                item.Product.SKU,
                item.Product.Name,
                item.Product.Location?.Zone ?? "Unknown",
                item.Quantity,
                item.Quantity * item.Product.Price))
            .ToList();
    }

    public static async Task SaveAsync(
        string filePath,
        List<StockReport> reports,
        bool writeIndented = true)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = writeIndented
        };

        string json = JsonSerializer.Serialize(reports, options);

        string? directory = Path.GetDirectoryName(
            Path.GetFullPath(filePath));

        if (directory != null)
            Directory.CreateDirectory(directory);

        await File.WriteAllTextAsync(filePath, json);
    }

    public static async Task<List<StockReport>> LoadAsync(
        string filePath)
    {
        string json = await File.ReadAllTextAsync(filePath);

        return JsonSerializer.Deserialize<List<StockReport>>(json)
            ?? throw new JsonException("Report is empty.");
    }
}