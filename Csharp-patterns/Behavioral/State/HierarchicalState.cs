namespace Csharp_patterns.Behavioral.State;

public static class HierarchicalState
{
    public static void Run()
    {
        var bot = new MiningBot();

        bot.Work();
        
        bot.FoundOre();
        bot.Work();
        
        bot.FoundEnemy();
        bot.Work();
    }
}

public abstract class BotState
{
    public virtual void Handle(MiningBot bot) { }
}

public abstract class WorkingState : BotState
{
    public override void Handle(MiningBot bot)
    {
        Console.WriteLine("Working");
    }
}

public class IdleState : BotState
{
    public override void Handle(MiningBot bot)
    {
        Console.WriteLine("Idle");
    }
}

public class MiningState : WorkingState
{
    public override void Handle(MiningBot bot)
    {
        base.Handle(bot);
        Console.WriteLine("Mining");
    }
}

public class CombatState : WorkingState
{
    public override void Handle(MiningBot bot)
    {
        base.Handle(bot);
        Console.WriteLine("Combat");
    }
}

public class MiningBot
{
    public MiningBot()
    {
        _state = new IdleState();
    }

    public void FoundOre() => _state = new MiningState();
    public void FoundEnemy() => _state = new CombatState();
    public void Work() => _state.Handle(this);

    private BotState _state;
}
