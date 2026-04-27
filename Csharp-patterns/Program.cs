using Csharp_patterns.Creational.Singleton;
using Csharp_patterns.Creational.FactoryMethod;
using Csharp_patterns.Creational.AbstractFactory;
using Csharp_patterns.Creational.Builder;
using Csharp_patterns.Creational.Prototype;
using Csharp_patterns.Creational.ObjectPool;
using Csharp_patterns.Creational.DependencyInjection;
using Csharp_patterns.Creational.Lazy;

namespace Csharp_patterns;

class Program
{
    static void Main()
    {
        Console.WriteLine("Singleton");
        DclSingletonTest.Run();
        LazySingletonTest.Run();
        StaticSingletonTest.Run();
        MonostateTest.Run();
        MultitonTest.Run();
        GenericSingletonTest.Run();

        Console.WriteLine("\nFactory method");
        FactoryMethodTest.Run();
        GenericFactoryTest.Run();
        StaticAbstractFactoryTest.Run();
        SimpleFactoryTest.Run();

        Console.WriteLine("\nAbstract factory");
        AbstractFactoryTest.Run();

        Console.WriteLine("\nBuilder");
        ClassicBuilderTest.Run();
        FluentBuilderTest.Run();
        RecursiveBuilderTest.Run();
        StepBuilderTest.Run();

        Console.WriteLine("\nPrototype");
        PrototypeTest.Run();
        RecordPrototypeTest.Run();

        Console.WriteLine("\nObject pool");
        ObjectPoolTest.Run();

        Console.WriteLine("\nOthers");
        DiTest.Run();
        LazyTest.Run();
    }
}