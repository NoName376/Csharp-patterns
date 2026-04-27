namespace Csharp_patterns.Creational.FactoryMethod;

public interface ICreatable<TSelf> where TSelf : ICreatable<TSelf>
{
    static abstract TSelf CreateDefault();
}

public class ModernProduct : ICreatable<ModernProduct>
{
    public string Name { get; init; } = "Default";
    public static ModernProduct CreateDefault() => new() { Name = "Modern Default" };
}

public static class StaticAbstractFactoryTest
{
    public static void Run()
    {
        var product = Create<ModernProduct>();
        Console.WriteLine($"Created: {product.Name}");
    }

    private static T Create<T>() where T : ICreatable<T> 
        => T.CreateDefault();
}
