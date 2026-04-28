namespace Csharp_patterns.Behavioral.Observer;

public static class WeakObserver
{
    public static void Run()
    {
        var dispatcher = new AchievementDispatcher();
        
        void RegisterTempWidget()
        {
            var widget = new UIWidget("QuestLog");
            dispatcher.Register(widget);
            dispatcher.Notify("Goblin Slayer");
        }

        RegisterTempWidget();

        Console.WriteLine("Cleaning up dead observers...");
        GC.Collect();
        GC.WaitForPendingFinalizers();

        dispatcher.Notify("Dragon Hunter");
    }
}

public interface IAchievementObserver
{
    public void OnAchievement(string name);
}

public class AchievementDispatcher
{
    public AchievementDispatcher()
    {
    }

    public void Register(IAchievementObserver observer)
    {
        _observers.Add(new WeakReference<IAchievementObserver>(observer));
    }

    public void Notify(string achievement)
    {
        Console.WriteLine($"Dispatching achievement: {achievement}");
        
        for (int i = _observers.Count - 1; i >= 0; i--)
        {
            if (_observers[i].TryGetTarget(out var observer))
            {
                observer.OnAchievement(achievement);
            }
            else
            {
                Console.WriteLine("Removing GC'ed observer.");
                _observers.RemoveAt(i);
            }
        }
    }

    private readonly List<WeakReference<IAchievementObserver>> _observers = new();
}

public class UIWidget : IAchievementObserver
{
    public UIWidget(string name)
    {
        _name = name;
    }

    public void OnAchievement(string name)
    {
        Console.WriteLine($"[UI {_name}] Displaying: {name}");
    }

    private readonly string _name;
}
