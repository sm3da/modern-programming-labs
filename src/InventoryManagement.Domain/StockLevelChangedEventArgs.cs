namespace InventoryManagement.Domain;

public class StockLevelChangedEventArgs : EventArgs
{
    public StockItem Item { get; }
    public int OldQuantity { get; }
    public int NewQuantity { get; }

    public StockLevelChangedEventArgs(
        StockItem item, int oldQuantity, int newQuantity)
    {
        Item = item;
        OldQuantity = oldQuantity;
        NewQuantity = newQuantity;
    }
}