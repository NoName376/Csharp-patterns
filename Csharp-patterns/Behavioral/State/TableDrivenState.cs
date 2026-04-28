namespace Csharp_patterns.Behavioral.State;

public static class TableDrivenState
{
    public static void Run()
    {
        var unit = new StealthUnit();

        unit.ProcessTrigger(Command.Observe);
        unit.ProcessTrigger(Command.Attack);
        unit.ProcessTrigger(Command.Panic);
    }
}

public enum UnitState { Hidden, Combat, Retreating }
public enum Command { Observe, Attack, Panic }

public class StealthUnit
{
    public StealthUnit()
    {
    }

    public void ProcessTrigger(Command command)
    {
        var key = (CurrentState, command);
        if (_transitions.TryGetValue(key, out var newState))
        {
            Console.WriteLine($"Changing state: {CurrentState} [{command}] => {newState}");
            CurrentState = newState;
        }
        else
        {
            Console.WriteLine($"Command {command} is invalid for state {CurrentState}");
        }
    }

    public UnitState CurrentState { get; private set; } = UnitState.Hidden;

    private readonly Dictionary<(UnitState, Command), UnitState> _transitions = new()
    {
        { (UnitState.Hidden, Command.Observe), UnitState.Hidden },
        { (UnitState.Hidden, Command.Attack), UnitState.Combat },
        { (UnitState.Combat, Command.Panic), UnitState.Retreating },
        { (UnitState.Combat, Command.Observe), UnitState.Combat }
    };
}
