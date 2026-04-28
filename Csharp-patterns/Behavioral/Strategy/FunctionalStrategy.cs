namespace Csharp_patterns.Behavioral.Strategy;

public static class FunctionalStrategy
{
    public static void Run()
    {
        var unit = new Soldier("BBBBBBBAAT");

        unit.ExecuteOrder(() => Console.WriteLine($"{unit.Name} is attack the enemy"));
        unit.ExecuteOrder(() => Console.WriteLine($"{unit.Name} is build a fort"));
    }
}

public class Soldier
{
    public Soldier(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public void ExecuteOrder(Action order)
    {
        order();
    }
}
