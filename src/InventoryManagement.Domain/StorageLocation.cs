namespace InventoryManagement.Domain;

public record StorageLocation(
    string Zone,
    int Shelf,
    int Position
);