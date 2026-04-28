namespace Csharp_patterns.Behavioral.Strategy;

public static class StaticStrategy
{
    public static void Run()
    {
        var paladin = new Hero<HolyProtection>();
        var mage = new Hero<ManaShield>();

        paladin.Defend();
        mage.Defend();
    }
}

public interface IDefenseStrategy
{
    public void Protect();
}

public class HolyProtection : IDefenseStrategy
{
    public void Protect() => Console.WriteLine("Divine shield activated");
}

public class ManaShield : IDefenseStrategy
{
    public void Protect() => Console.WriteLine("Magical barrier absorbing damage");
}

public class Hero<TStrategy> where TStrategy : IDefenseStrategy, new()
{
    public Hero()
    {
    }

    public void Defend()
    {
        _strategy.Protect();
    }

    private readonly TStrategy _strategy = new();
}
