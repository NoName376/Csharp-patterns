namespace Csharp_patterns.SOLID.OCP;

using System;

public static class OcpDemo
{
    public static void Run()
    {
        var bad = new BadCalculator();
        bad.Calculate("Fire");

        var good = new Calculator();
        good.Calculate(new FireSpell());
    }
}

public class BadCalculator
{
    public void Calculate(string type)
    {
        if (type == "Fire") 
            Console.WriteLine("Fire damage");
        else if (type == "Ice")
            Console.WriteLine("Ice damage");
    }
}

public class Calculator
{
    public void Calculate(ISpell spell)
    {
        spell.Cast();
    }
}

public interface ISpell
{
    public void Cast();
}

public class FireSpell : ISpell
{
    public void Cast() 
        => Console.WriteLine("Fire");
}

public class IceSpell : ISpell
{
    public void Cast() 
        => Console.WriteLine("Ice");
}
