namespace InventoryManagement.Domain;

public interface IStockOperation
{
    void Execute(Warehouse warehouse, int productId, int quantity);
}