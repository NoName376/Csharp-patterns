namespace Csharp_patterns.Creational.Singleton;

public static class StaticSingletonTest
{
    public static void Run()
    {
        var singleton = StaticSingleton.Instance;
        singleton.Test();
    }
}

public class StaticSingleton
{
    public static readonly StaticSingleton Instance = new();

    private StaticSingleton() { }

    static StaticSingleton() { }

    public void Test() => Console.WriteLine($"[{nameof(StaticSingleton)}] Test");
}


