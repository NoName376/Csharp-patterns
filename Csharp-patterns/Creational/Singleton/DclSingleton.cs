namespace Csharp_patterns.Creational.Singleton;

public static class DclSingletonTest
{
    public static void Run()
    {
        var singleton = DclSingleton.Instance;
        singleton.Test();
    }
}

public class DclSingleton
{
    public static DclSingleton Instance
    {
        get
        {
            if (_instance == null)
            {
                using (Lock.EnterScope())
                {
                    _instance ??= new DclSingleton();
                }
            }
            return _instance;
        }
    }
    
    public void Test() => Console.WriteLine($"[{nameof(DclSingleton)}] Test");

    
    private static readonly Lock Lock = new();
    private static volatile DclSingleton? _instance;

    private DclSingleton() { }
}