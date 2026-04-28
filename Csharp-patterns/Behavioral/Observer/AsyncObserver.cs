namespace Csharp_patterns.Behavioral.Observer;

public static class AsyncObserver
{
    public static async Task Run()
    {
        var server = new GameServer();
        var logger = new AsyncLogger();
        var database = new AsyncDbSaver();

        server.Register(logger);
        server.Register(database);

        await server.BroadcastMessage("World server is restarting in 5 minutes");
    }
}

public interface IAsyncObserver
{
    public Task OnMessageReceived(string message);
}

public class GameServer
{
    public GameServer()
    {
    }

    public void Register(IAsyncObserver observer)
    {
        _observers.Add(observer);
    }

    public async Task BroadcastMessage(string message)
    {
        Console.WriteLine($"Server broadcasting: {message}");
        
        var tasks = new List<Task>();
        foreach (var observer in _observers)
        {
            tasks.Add(observer.OnMessageReceived(message));
        }

        await Task.WhenAll(tasks);
    }

    private readonly List<IAsyncObserver> _observers = new();
}

public class AsyncLogger : IAsyncObserver
{
    public async Task OnMessageReceived(string message)
    {
        await Task.Delay(100);
        Console.WriteLine($"Saved to file: {message}");
    }
}

public class AsyncDbSaver : IAsyncObserver
{
    public async Task OnMessageReceived(string message)
    {
        await Task.Delay(200);
        Console.WriteLine($"Saved to database: {message}");
    }
}
