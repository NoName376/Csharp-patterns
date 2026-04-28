using System;

namespace Csharp_patterns.Behavioral.Strategy;

public static class StandardStrategy
{
    public static void Run()
    {
        var unit = new StrategyUnit(new SwordAttack());
        unit.Attack();

        unit.ChangeAttack(new BowAttack());
        unit.Attack();
    }
}

public class StrategyUnit
{
    public StrategyUnit(IAttackStrategy strategy)
    {
        Strategy = strategy;
    }
    
    public IAttackStrategy Strategy { get; private set; }

    public void ChangeAttack(IAttackStrategy strategy)
        => Strategy = strategy;
    
    public void Attack()
        => Strategy.Attack();
}

public class SwordAttack : IAttackStrategy
{
    public void Attack()
        => Console.WriteLine("This is short-distance sword attack!!");
}

public class BowAttack : IAttackStrategy
{
    public void Attack()
        => Console.WriteLine("This is long-distance bow attack!!");
}

public interface IAttackStrategy
{
    public void Attack();
}
