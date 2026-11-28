using InventoryManagement.Domain;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace InventoryManagement.Tests;

public class StockApplicationServiceTests
{
    private Warehouse CreateWarehouse()
    {
        var warehouse = new Warehouse();

        var product = new Product(1, 500m)
        {
            Name = "Mouse",
            SKU = "MOU-001"
        };

        warehouse.AddProduct(product);
        warehouse.ReceiveStock(1, 10);

        return warehouse;
    }

    [Fact]
    public void IssueStock_Success_SendsNotification()
    {
        var warehouse = CreateWarehouse();
        var notifier = new InMemoryStockNotifier();

        var service = new StockApplicationService(
            warehouse,
            notifier,
            NullLogger<StockApplicationService>.Instance);

        service.IssueStock(1, 3);

        Assert.Equal(7, warehouse.Items[0].Quantity);
        Assert.Single(notifier.Messages);
        Assert.Equal(
            "Mouse: remaining quantity 7",
            notifier.Messages[0]);
    }

    [Fact]
    public void IssueStock_Failure_DoesNotSendNotification()
    {
        var warehouse = CreateWarehouse();
        var notifier = new InMemoryStockNotifier();

        var service = new StockApplicationService(
            warehouse,
            notifier,
            NullLogger<StockApplicationService>.Instance);

        Assert.Throws<DomainRuleViolationException>(() =>
            service.IssueStock(1, 100));

        Assert.Equal(10, warehouse.Items[0].Quantity);
        Assert.Empty(notifier.Messages);
    }
}