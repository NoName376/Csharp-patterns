namespace Csharp_patterns.Behavioral.State;

public static class StandardState
{
    public static void Run()
    {
        var warrior = new Warrior();

        warrior.Action();
        
        warrior.SetState(new BerserkState());
        warrior.Action();
        
        warrior.SetState(new TiredState());
        warrior.Action();
    }
}

public interface IWarriorState
{
    public void Handle(Warrior context);
}

public class Warrior
{
    public Warrior()
    {
        _state = new NormalState();
    }

    public void SetState(IWarriorState state)
        => _state = state;

    public void Action()
        => _state.Handle(this);

    private IWarriorState _state;
}

public class NormalState : IWarriorState
{
    public void Handle(Warrior context)
        => Console.WriteLine("Normal");
}

public class BerserkState : IWarriorState
{
    public void Handle(Warrior context)
        => Console.WriteLine("Warrior is in RAGE");
}

public class TiredState : IWarriorState
{
    public void Handle(Warrior context)
        => Console.WriteLine("Warrior is exhausted");
}
