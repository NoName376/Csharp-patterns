namespace Csharp_patterns.Behavioral.Visitor.DoubleDispatch;

using System;

public static class BindingExams
{
    public static void Run()
    {
        var warrior = new Warrior();
        Weapon weapon = new Sword();
        warrior.Attack(weapon); 
        
        weapon.Identify(); 
        
        IDefense armor = new PlateArmor();
        IDefense shield = new MagicShield();
        
        weapon.Strike(armor); 
        weapon.Strike(shield);
    }
}

public abstract class Weapon
{
    public virtual void Identify()
        => Console.WriteLine("Base Weapon");

    public abstract void Strike(IDefense defense);
}

public interface IDefense
{
    public void Accept(Weapon weapon);
}

public class Sword : Weapon
{
    public override void Identify()
        => Console.WriteLine("Sword");

    public override void Strike(IDefense defense)
        => defense.Accept(this);
}

public class PlateArmor : IDefense
{
    public void Accept(Weapon weapon)
    {
        if (weapon is Sword)
            Console.WriteLine("Sword vs Plate Armor");
    }
}

public class MagicShield : IDefense
{
    public void Accept(Weapon weapon)
    {
        if (weapon is Sword)
            Console.WriteLine("Sword vs Magic Shield");
    }
}

public class Warrior
{
    public Warrior() { }

    public void Attack(Weapon weapon)
        => Console.WriteLine("Generic Attack");

    public void Attack(Sword sword)
        => Console.WriteLine("Sword Strike");
}