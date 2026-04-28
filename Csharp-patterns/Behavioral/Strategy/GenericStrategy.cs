namespace Csharp_patterns.Behavioral.Strategy;

public static class GenericStrategy
{
    public static void Run()
    {
        var firePower = new Skill<FireStrike>();
        var frostPower = new Skill<FrostNova>();

        firePower.Activate();
        frostPower.Activate();
    }
}

public interface ISkillEffect
{
    public void Apply();
}

public class FireStrike : ISkillEffect
{
    public void Apply() => Console.WriteLine("Burning");
}

public class FrostNova : ISkillEffect
{
    public void Apply() => Console.WriteLine("Freezing");
}

public class Skill<TEffect> where TEffect : ISkillEffect, new()
{
    public Skill()
    {
    }

    public void Activate()
    {
        _effect.Apply();
    }

    private readonly TEffect _effect = new();
}
