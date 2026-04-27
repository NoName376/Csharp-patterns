namespace Csharp_patterns.SOLID.LSP;

using System;

public static class LspDemo
{
    public static void Run()
    {
        Bird bad = new Ostrich();
        bad.Fly();

        IMovable good = new Knight();
        good.Move();
    }
}

public class Bird
{
    public virtual void Fly() 
        => Console.WriteLine("Flying");
}

public class Ostrich : Bird
{
    public override void Fly() 
        => throw new Exception("Can't fly");
}

public interface IMovable
{
    public void Move();
}

public class Knight : IMovable
{
    public void Move() 
        => Console.WriteLine("Riding");
}

public class Crow : IMovable
{
    public void Move()
        => Console.WriteLine("Flying");
}
