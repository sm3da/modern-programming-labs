public class InMemoryStockNotifier : IStockNotifier
{
    private readonly List<string> _messages = new();

    public IReadOnlyList<string> Messages =>
        _messages.AsReadOnly();

    public void Notify(string message)
    {
        _messages.Add(message);
    }
}