namespace Csharp_patterns.Behavioral.State;

public static class DelegateState
{
    public static void Run()
    {
        var machine = new PowerGenerator();

        machine.Update();
        
        machine.Switch();
        machine.Update();
        
        machine.Switch();
        machine.Update();
    }
}

public class PowerGenerator
{
    public PowerGenerator()
    {
        _state = Off;
    }

    public void Switch()
    {
        if (_state == Off) _state = On;
        else _state = Off;
    }

    public void Update()
    {
        _state();
    }

    private void On()
    {
        Console.WriteLine("On");
    }

    private void Off()
    {
        Console.WriteLine("Off");
    }

    private Action _state;
}
