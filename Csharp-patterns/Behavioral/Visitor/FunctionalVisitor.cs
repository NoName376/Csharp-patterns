namespace Csharp_patterns.Behavioral.Visitor;

public static class FunctionalVisitor
{
    public static void Run()
    {
        var elements = new List<object> { new Gold(), new Mana() };
        
        var gatherer = new GatheringVisitor();
        gatherer.Register<Coin>(g => Console.WriteLine($"Gathered {g.Amount} gold coins."));
        gatherer.Register<Mana>(m => Console.WriteLine($"Gathered {m.Points} mana points."));

        Console.WriteLine("Testing Functional Visitor:");
        foreach (var element in elements)
        {
            gatherer.Visit(element);
        }
    }
}

public class Coin
{
    public int Amount
        => 50;
}

public class Mana
{
    public int Points
        => 20;
}

public class GatheringVisitor
{
    public GatheringVisitor()
    {
    }

    public void Register<T>(Action<T> action)
        => _actions[typeof(T)] = obj => action((T)obj);

    public void Visit(object element)
    {
        if (_actions.TryGetValue(element.GetType(), out var action))
        {
            action(element);
        }
        else
        {
            Console.WriteLine($"No action registered for {element.GetType().Name}");
        }
    }

    private readonly Dictionary<Type, Action<object>> _actions = new();
}
