namespace Csharp_patterns.Behavioral.Adapter;

public static class TwoWayAdapter
{
    public static void Run()
    {
        var spellBlade = new SpellBlade();
        
        UseAsSword(spellBlade);
        UseAsWand(spellBlade);
    }

    private static void UseAsSword(ISword sword)
        => sword.Swing();

    private static void UseAsWand(IWand wand)
        => wand.Cast();
}

public interface ISword
{
    public void Swing();
}

public interface IWand
{
    public void Cast();
}

public class SpellBlade : ISword, IWand
{
    public SpellBlade()
    {
    }

    public void Swing()
        => Console.WriteLine("Swinging the blade with physical force");

    public void Cast()
        => Console.WriteLine("Casting a spell through the blade");
}
