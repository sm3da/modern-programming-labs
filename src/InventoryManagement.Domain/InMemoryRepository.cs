namespace InventoryManagement.Domain;

public class InMemoryRepository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public bool Remove(T item)
    {
        return _items.Remove(item);
    }

    public IReadOnlyCollection<T> GetAll()
    {
        return _items.AsReadOnly();
    }
}