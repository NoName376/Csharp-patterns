namespace Csharp_patterns.Behavioral.Adapter;

public static class ClassAdapter
{
    public static void Run()
    {
        IUnit adapter = new KnightAdapter();
        
        adapter.Attack();
        adapter.Move();
    }
}

public class KnightAdapter : LegacyKnight, IUnit
{
    public KnightAdapter()
    {
    }

    public void Attack()
        => PerformSwing();

    public void Move()
        => RideHorse();
}

public class LegacyKnight
{
    public void PerformSwing()
        => Console.WriteLine("Legacy Knight swings a heavy sword");

    public void RideHorse()
        => Console.WriteLine("Legacy Knight rides a horse");
}
