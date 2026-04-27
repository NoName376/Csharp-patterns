namespace Csharp_patterns.Creational.FactoryMethod;

public interface ILogger
{
    void Log(string message);
}

public class FileLogger : ILogger
{
    public void Log(string message) => Console.WriteLine($"[File] {message}");
}

public class DBLogger : ILogger
{
    public void Log(string message) => Console.WriteLine($"[DB] {message}");
}

public abstract class LoggerProvider
{
    public abstract ILogger CreateLogger();

    public void LogInfo(string message) 
        => CreateLogger().Log(message);
}

public class FileLoggerProvider : LoggerProvider
{
    public override ILogger CreateLogger() => new FileLogger();
}

public class DBLoggerProvider : LoggerProvider
{
    public override ILogger CreateLogger() => new DBLogger();
}

public static class FactoryMethodTest
{
    public static void Run()
    {
        LoggerProvider provider = new FileLoggerProvider();
        provider.LogInfo("System started");
    }
}
