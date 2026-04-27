namespace Csharp_patterns.Creational.AbstractFactory;

public static class AbstractFactoryTest
{
    public static void Run()
    {
        IUiFactory factory = new WinFactory();
        
        factory.CreateButton().Click();
        factory.CreateWindow().Open();
    }
}

public interface IUiFactory
{
    public IButton CreateButton();
    public IWindow CreateWindow();
}

public class WinFactory : IUiFactory
{
    public IButton CreateButton() => new WinButton();
    public IWindow CreateWindow() => new WinWindow();
}

public class MacFactory : IUiFactory
{
    public IButton CreateButton() => new MacButton();
    public IWindow CreateWindow() => new MacWindow();
}

public class WinButton : IButton { public void Click() => Console.WriteLine("Win Click"); }
public class WinWindow : IWindow { public void Open() => Console.WriteLine("Win Open"); }

public class MacButton : IButton { public void Click() => Console.WriteLine("Mac Click"); }
public class MacWindow : IWindow { public void Open() => Console.WriteLine("Mac Open"); }

public interface IButton
{
    public void Click();
}

public interface IWindow
{
    public void Open();
}