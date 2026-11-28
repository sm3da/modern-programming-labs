using InventoryManagement.Domain;

public class LowStockNotificationService
{
    public void Handle(object? sender, StockLevelChangedEventArgs e)
    {
        if (e.NewQuantity <= 5)
        {
            Console.WriteLine(
                $"[NOTIFICATION] Low stock: {e.Item.Product.Name}, " +
                $"quantity: {e.NewQuantity}");
        }
    }
}