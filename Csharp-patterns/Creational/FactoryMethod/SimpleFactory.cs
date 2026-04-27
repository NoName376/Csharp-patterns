namespace Csharp_patterns.Creational.FactoryMethod;

public enum ProductType { A, B }
public interface IProduct { }
public class ProductA : IProduct { }
public class ProductB : IProduct { }

public static class SimpleFactory
{
    public static IProduct Create(ProductType type) => type switch
    {
        ProductType.A => new ProductA(),
        ProductType.B => new ProductB(),
        _ => throw new ArgumentException(nameof(type))
    };
}

public static class SimpleFactoryTest
{
    public static void Run()
    {
        var p = SimpleFactory.Create(ProductType.A);
        Console.WriteLine($"Created: {p.GetType().Name}");
    }
}
