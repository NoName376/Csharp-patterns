namespace Csharp_patterns.Creational.FactoryMethod;

public interface IProcessor
{
    void Process();
}

public class FastProcessor : IProcessor
{
    public void Process() => Console.WriteLine("Fast processing");
}

public class GenericFactory<T> where T : IProcessor, new()
{
    public T Create() => new();
}

public static class GenericFactoryTest
{
    public static void Run()
    {
        var factory = new GenericFactory<FastProcessor>();
        factory.Create().Process();
    }
}
