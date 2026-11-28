using InventoryManagement.Domain;
using Xunit;

namespace InventoryManagement.Tests;

public class WarehouseTests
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

        return warehouse;
    }

    [Fact]
    public void ReceiveStock_IncreasesQuantity()
    {
        // Arrange
        var warehouse = CreateWarehouse();

        // Act
        warehouse.ReceiveStock(1, 10);

        // Assert
        Assert.Equal(10, warehouse.Items[0].Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void ReceiveStock_InvalidQuantity_ThrowsException(int quantity)
    {
        // Arrange
        var warehouse = CreateWarehouse();

        // Act and Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            warehouse.ReceiveStock(1, quantity));

        Assert.Equal(0, warehouse.Items[0].Quantity);
    }

    [Fact]
    public void IssueStock_DecreasesQuantity()
    {
        // Arrange
        var warehouse = CreateWarehouse();
        warehouse.ReceiveStock(1, 10);

        // Act
        warehouse.IssueStock(1, 4);

        // Assert
        Assert.Equal(6, warehouse.Items[0].Quantity);
    }
        [Fact]
    public void IssueStock_ExceedsQuantity_ThrowsException()
    {
        // Arrange
        var warehouse = CreateWarehouse();
        warehouse.ReceiveStock(1, 10);

        // Act and Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            warehouse.IssueStock(1, 20));

        Assert.Equal(10, warehouse.Items[0].Quantity);
        Assert.Single(warehouse.Movements);
    }

    [Fact]
    public void IssueStock_WhenInvalid_DoesNotRaiseEvent()
    {
        // Arrange
        var warehouse = CreateWarehouse();
        warehouse.ReceiveStock(1, 10);

        int eventCount = 0;

        warehouse.StockLevelChanged += (_, _) =>
            eventCount++;

        // Act and Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            warehouse.IssueStock(1, 20));

        Assert.Equal(0, eventCount);
        Assert.Equal(10, warehouse.Items[0].Quantity);
    }

    [Fact]
    public void StockLevelChanged_NotifiesTwoSubscribers()
    {
        // Arrange
        var warehouse = CreateWarehouse();

        int firstSubscriber = 0;
        int secondSubscriber = 0;

        warehouse.StockLevelChanged += (_, _) =>
            firstSubscriber++;

        warehouse.StockLevelChanged += (_, _) =>
            secondSubscriber++;

        // Act
        warehouse.ReceiveStock(1, 10);

        // Assert
        Assert.Equal(1, firstSubscriber);
        Assert.Equal(1, secondSubscriber);
    }
}