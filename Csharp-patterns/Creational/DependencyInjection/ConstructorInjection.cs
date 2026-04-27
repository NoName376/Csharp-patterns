namespace Csharp_patterns.Creational.DependencyInjection;

public interface IService { void Execute(); }
public class ActualService : IService { public void Execute() => Console.WriteLine("Executed"); }

public class Client
{
    private readonly IService _service;
    public Client(IService service) => _service = service;
    public void Run() => _service.Execute();
}

public static class DiTest
{
    public static void Run()
    {
        IService service = new ActualService();
        var client = new Client(service);
        client.Run();
    }
}
