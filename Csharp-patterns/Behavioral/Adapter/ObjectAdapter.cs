namespace Csharp_patterns.Behavioral.Adapter;

public static class ObjectAdapter
{
    public static void Run()
    {
        var legacyArcher = new LegacyArcher();
        var adaptedUnit = new ArcherAdapter(legacyArcher);

        adaptedUnit.Attack();
        adaptedUnit.Move();
    }
}

public class ArcherAdapter : IUnit
{
    public ArcherAdapter(LegacyArcher archer)
    {
        _archer = archer;
    }

    public void Attack()
        => _archer.ShootArrow();

    public void Move()
        => _archer.Walk();

    private readonly LegacyArcher _archer;
}

public class LegacyArcher
{
    public void ShootArrow()
        => Console.WriteLine("Legacy Archer shoots an arrow");

    public void Walk()
        => Console.WriteLine("Legacy Archer walks");
}
