namespace Csharp_patterns.Behavioral.Adapter;

public static class PluggableAdapter
{
    public static void Run()
    {
        var legacyUnit = new LegacyMercenary();
        
        var adaptedUnit = new FlexibleUnit(
            attackAction: legacyUnit.ContractAttack,
            moveAction: () => legacyUnit.ContractMove(10)
        );

        adaptedUnit.Attack();
        adaptedUnit.Move();
    }
}

public class FlexibleUnit : IUnit
{
    public FlexibleUnit(Action attackAction, Action moveAction)
    {
        _attackAction = attackAction;
        _moveAction = moveAction;
    }

    public void Attack()
        => _attackAction?.Invoke();

    public void Move()
        => _moveAction?.Invoke();

    private readonly Action _attackAction;
    private readonly Action _moveAction;
}

public class LegacyMercenary
{
    public void ContractAttack()
        => Console.WriteLine("Mercenary attacks for gold!");

    public void ContractMove(int distance)
        => Console.WriteLine($"Mercenary moves {distance} steps.");
}
