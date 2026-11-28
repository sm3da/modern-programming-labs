using InventoryManagement.Domain;

public class StockApplicationService
{
    private readonly Warehouse _warehouse;
    private readonly IStockNotifier _notifier;

    public StockApplicationService(
        Warehouse warehouse,
        IStockNotifier notifier)
    {
        _warehouse = warehouse;
        _notifier = notifier;
    }

    public void IssueStock(int productId, int quantity)
    {
        _warehouse.IssueStock(productId, quantity);

        var item = _warehouse.Items
            .Single(x => x.Product.Id == productId);

        _notifier.Notify(
            $"{item.Product.Name}: remaining quantity {item.Quantity}");
    }
}