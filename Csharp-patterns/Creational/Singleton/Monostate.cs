namespace Csharp_patterns.Creational.Singleton;

public static class MonostateTest
{
    public static void Run()
    {
        var m1 = new Monostate { State = 42 };
        var m2 = new Monostate();
        m2.Test();
    }
}

public class Monostate
{
    private static int _state;
    public int State
    {
        get => _state;
        set => _state = value;
    }

    public void Test() => Console.WriteLine($"[{nameof(Monostate)}] State: {_state}");
}
