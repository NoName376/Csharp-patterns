using System.Collections.Concurrent;

namespace Csharp_patterns.Creational.Singleton;

public static class MultitonTest
{
    public static void Run()
    {
        Multiton.Get(LogLevel.Info).Log("Info message");
        Multiton.Get(LogLevel.Info).Log("Another info");
        Multiton.Get(LogLevel.Error).Log("Error message");
    }
}

public class Multiton
{
    private static readonly ConcurrentDictionary<LogLevel, Multiton> Instances = new();

    public static Multiton Get(LogLevel level) 
        => Instances.GetOrAdd(level, _ => new Multiton());

    private Multiton() { }

    public void Log(string msg) => Console.WriteLine($"[{GetHashCode()}] {msg}");
}

public enum LogLevel { Info, Error, Warning }
