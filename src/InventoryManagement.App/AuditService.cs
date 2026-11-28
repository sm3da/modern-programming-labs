using InventoryManagement.Domain;

public class AuditService
{
    public void Handle(object? sender, StockLevelChangedEventArgs e)
    {
        Console.WriteLine(
            $"[AUDIT] {e.Item.Product.Name}: " +
            $"{e.OldQuantity} -> {e.NewQuantity}");
    }
}