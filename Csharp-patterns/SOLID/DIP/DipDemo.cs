namespace Csharp_patterns.SOLID.DIP;

using System;

public static class DipDemo
{
    public static void Run()
    {
        var bad = new BadGame();
        bad.Start();

        var input = new Keyboard();
        var good = new GoodGame(input);
        good.Start();
    }
}

public class BadGame
{
    public BadGame()
    {
        _keyboard = new Keyboard();
    }

    public void Start() 
        => _keyboard.Press();

    private readonly Keyboard _keyboard;
}

public class GoodGame
{
    public GoodGame(IInput input)
    {
        _input = input;
    }

    public void Start() 
        => _input.Press();

    private readonly IInput _input;
}

public interface IInput
{
    public void Press();
}

public class Keyboard : IInput
{
    public void Press() 
        => Console.WriteLine("Key");
}

public class Gamepad : IInput
{
    public void Press() 
        => Console.WriteLine("Button");
}
