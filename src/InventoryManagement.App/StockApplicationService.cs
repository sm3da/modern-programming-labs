using InventoryManagement.Domain;
using Microsoft.Extensions.Logging;

public class StockApplicationService
{
    private readonly Warehouse _warehouse;
    private readonly IStockNotifier _notifier;
    private readonly ILogger<StockApplicationService> _logger;

    public StockApplicationService(
        Warehouse warehouse,
        IStockNotifier notifier,
        ILogger<StockApplicationService> logger)
    {
        _warehouse = warehouse;
        _notifier = notifier;
        _logger = logger;
    }

    public void IssueStock(int productId, int quantity)
    {
        _logger.LogInformation(
            "Issuing {Quantity} units of product {ProductId}",
            quantity, productId);

        try
        {
            _warehouse.IssueStock(productId, quantity);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                "Stock issue rejected: {Reason}", ex.Message);

            throw;
        }

        var item = _warehouse.Items
            .Single(x => x.Product.Id == productId);

        _notifier.Notify(
            $"{item.Product.Name}: remaining quantity {item.Quantity}");

        _logger.LogInformation(
            "Stock issued successfully. Remaining: {Quantity}",
            item.Quantity);
    }
}