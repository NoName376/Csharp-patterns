namespace Csharp_patterns.Behavioral.Visitor;

public static class AcyclicVisitor
{
    public static void Run()
    {
        var elements = new IBaseElement[] { new Soldier(), new Tank() };
        var damageVisitor = new DamageVisitor();

        Console.WriteLine("Testing Acyclic Visitor:");
        foreach (var element in elements)
        {
            element.Accept(damageVisitor);
        }
    }
}

public interface IVisitor { }

public interface ISoldierVisitor : IVisitor
{
    public void Visit(Soldier soldier);
}

public interface ITankVisitor : IVisitor
{
    public void Visit(Tank tank);
}

public interface IBaseElement
{
    public void Accept(IVisitor visitor);
}

public class Soldier : IBaseElement
{
    public void Accept(IVisitor visitor)
    {
        if (visitor is ISoldierVisitor soldierVisitor)
        {
            soldierVisitor.Visit(this);
        }
    }
}

public class Tank : IBaseElement
{
    public void Accept(IVisitor visitor)
    {
        if (visitor is ITankVisitor tankVisitor)
        {
            tankVisitor.Visit(this);
        }
    }
}

public class DamageVisitor : ISoldierVisitor, ITankVisitor
{
    public void Visit(Soldier soldier)
        => Console.WriteLine("Soldier took 10 damage.");

    public void Visit(Tank tank)
        => Console.WriteLine("Tank armor absorbed damage.");
}
