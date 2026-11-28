public class ConsoleStockNotifier : IStockNotifier
{
    public void Notify(string message)
    {
        Console.WriteLine($"[NOTIFICATION] {message}");
    }
}