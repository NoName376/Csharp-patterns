namespace Csharp_patterns.Creational.Singleton;

public static class GenericSingletonTest
{
    public static void Run()
    {
        var singleton = GenericSingleton<MyService>.Instance;
        singleton.DoWork();
    }
}


public abstract class GenericSingleton<T> where T : class
{
    private static readonly Lazy<T> Lazy = new(() => 
    {
        var ctors = typeof(T).GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        
        if (!ctors.Any(c => c.IsPrivate && c.GetParameters().Length == 0))
            throw new InvalidOperationException($"{typeof(T).Name} must have a private parameterless constructor!!!");
            
        return (T)Activator.CreateInstance(typeof(T), true)!;
    }, LazyThreadSafetyMode.ExecutionAndPublication);

    public static T Instance => Lazy.Value;
}

public class MyService : GenericSingleton<MyService>
{
    public void DoWork() => Console.WriteLine("Working...");
    
    private MyService() { }
}

