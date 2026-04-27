namespace Csharp_patterns.Creational.Lazy;

public class ExpensiveObject
{
    public ExpensiveObject()
    {
        Console.WriteLine("Heavy initialization");
        Thread.Sleep(100);
    }

    public void Use() => Console.WriteLine("Used");
}

public class LazyPattern
{
    private readonly Lazy<ExpensiveObject> _lazyObject = new(() => new ExpensiveObject());

    public void Process()
    {
        Console.WriteLine("Pre-use");
        _lazyObject.Value.Use();
    }
}

public static class LazyTest
{
    public static void Run() => new LazyPattern().Process();
}
