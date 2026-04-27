namespace Csharp_patterns.Creational.Singleton;

public static class LazySingletonTest
{
    public static void Run()
    {
        var singleton = LazySingleton.Instance;
        singleton.Test();
    }
}

public class LazySingleton
{
    private static readonly Lazy<LazySingleton> Lazy = 
        new(() => new LazySingleton(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static LazySingleton Instance => Lazy.Value;

    private LazySingleton() { }

    public void Test() => Console.WriteLine($"[{nameof(LazySingleton)}] Test");
}