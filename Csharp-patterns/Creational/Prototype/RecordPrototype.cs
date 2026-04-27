namespace Csharp_patterns.Creational.Prototype;

public record Person(string Name, int Age, Address Info);
public record Address(string City);

public static class RecordPrototypeTest
{
    public static void Run()
    {
        var p1 = new Person("Alice", 25, new Address("London"));
        var p2 = p1 with { Name = "Bob" };

        Console.WriteLine($"P1: {p1}");
        Console.WriteLine($"P2: {p2}");
    }
}
