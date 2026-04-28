namespace Csharp_patterns.Behavioral.Visitor;

public static class ReflectiveVisitor
{
    public static void Run()
    {
        var elements = new object[] { new Potion(), new Gold(), new Sword() };
        var calc = new ValueCalculator();

        foreach (var element in elements)
        {
            calc.Visit(element);
        }

        Console.WriteLine($"Total value: {calc.TotalValue}");
    }
}

public class Potion
{
    public int Cost
        => 15;
}

public class Gold
{
    public int Count
        => 100;
}

public class Sword
{
    public int Sharpness
        => 50;
}

public class ValueCalculator
{
    public ValueCalculator()
    {
    }

    public int TotalValue { get; private set; }

    public void Visit(object element)
    {
        var method = GetType().GetMethod("Process", new[] { element.GetType() });
        if (method != null)
        {
            method.Invoke(this, new[] { element });
        }
        else
        {
            Console.WriteLine($"Unknown element: {element.GetType().Name}");
        }
    }

    public void Process(Potion p)
        => TotalValue += p.Cost;

    public void Process(Gold g)
        => TotalValue += g.Count;

    public void Process(Sword s)
        => TotalValue += 500;
}
