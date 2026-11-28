namespace InventoryManagement.Domain;

public static class StockItemExtensions
{
    public static bool IsLowStock(this StockItem item)
    {
        return item.Quantity <= 5;
    }

    public static string GetSummary(this StockItem item)
    {
        return $"{item.Product.Name} | " +
               $"SKU: {item.Product.SKU} | " +
               $"Quantity: {item.Quantity} | " +
               $"Status: {item.Status}";
    }

    extension(StockItem item)
    {
        public decimal TotalValue =>
            item.Quantity * item.Product.Price;
    }
}