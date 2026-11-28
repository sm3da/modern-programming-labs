using InventoryManagement.Domain;

public static class TestData
{
    public static InMemoryRepository<Warehouse> Create()
    {
        var repository = new InMemoryRepository<Warehouse>();

        var warehouse1 = new Warehouse();
        var warehouse2 = new Warehouse();

        repository.Add(warehouse1);
        repository.Add(warehouse2);

        string[] names =
        {
            "Laptop", "Mouse", "Keyboard", "Monitor",
            "Printer", "Scanner", "Headphones", "Webcam",
            "Router", "SSD", "HDD", "USB Drive",
            "Tablet", "Smartphone", "Microphone", "Speaker",
            "Cable", "Charger", "Battery", "Adapter"
        };

        int[] quantities =
        {
            3, 25, 0, 120, 8,
            15, 4, 50, 12, 35,
            2, 80, 6, 18, 0,
            45, 150, 10, 90, 20
        };

        for (int i = 0; i < names.Length; i++)
        {
            var product = new Product(i + 1, (i + 1) * 100m)
            {
                Name = names[i],
                SKU = $"SKU-{i + 1:D3}",
                Location = new StorageLocation(
                    i % 2 == 0 ? "A" : "B",
                    i / 5 + 1,
                    i + 1)
            };

            var warehouse = i < 10 ? warehouse1 : warehouse2;

            warehouse.AddProduct(product);

            int issueCount = i % 4;
            int initialQuantity = quantities[i] + issueCount;

            if (initialQuantity > 0)
                warehouse.ReceiveStock(product.Id, initialQuantity);

            for (int j = 0; j < issueCount; j++)
            {
                warehouse.IssueStock(product.Id, 1);
            }
        }

        return repository;
    }
}