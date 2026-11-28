namespace InventoryManagement.Domain;

public class IssueOperation : IStockOperation
{
    public void Execute(Warehouse warehouse, int productId, int quantity)
    {
        warehouse.IssueStock(productId, quantity);
    }
}