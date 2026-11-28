namespace InventoryManagement.Domain;

public class ReceiptOperation : IStockOperation
{
    public void Execute(Warehouse warehouse, int productId, int quantity)
    {
        warehouse.ReceiveStock(productId, quantity);
    }
}