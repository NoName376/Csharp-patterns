namespace Csharp_patterns.SOLID.ISP;

using System;

public static class IspDemo
{
    public static void Run()
    {
        IAllInOne bad = new Warrior();
        bad.Work();

        IAttacker good = new Paladin();
        good.Attack();
    }
}

public interface IAllInOne
{
    void Attack();
    void Work();
}

public class Warrior : IAllInOne
{
    public void Attack() 
        => Console.WriteLine("Attack");
    public void Work() 
        => throw new Exception("Won't work");
}

public interface IAttacker
{
    void Attack();
}

public interface IWorker
{
    void Work();
}

public class Paladin : IAttacker
{
    public void Attack() 
        => Console.WriteLine("Holy attack");
}

public class Peon : IAttacker, IWorker
{
    public void Attack() 
        => Console.WriteLine("Hit");
    public void Work() 
        => Console.WriteLine("Build");
}
