namespace Csharp_patterns.Behavioral.Observer;

public static class ReactiveObserver
{
    public static void Run()
    {
        var boss = new BossUnit("Ragnaros");
        var tracker = new KillTracker();

        using (boss.Subscribe(tracker))
        {
            boss.ReceiveDamage(1000);
        }
    }
}

public class BossUnit : IObservable<string>
{
    public BossUnit(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public void ReceiveDamage(int amount)
    {
        Console.WriteLine($"{Name} died!");
        Notify(Name);
    }

    public IDisposable Subscribe(IObserver<string> observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
            
        return new Unsubscriber(_observers, observer);
    }

    private void Notify(string message)
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(message);
            observer.OnCompleted();
        }
    }

    private readonly List<IObserver<string>> _observers = new();

    private class Unsubscriber : IDisposable
    {
        public Unsubscriber(List<IObserver<string>> observers, IObserver<string> observer)
        {
            _observers = observers;
            _observer = observer;
        }

        public void Dispose()
        {
            if (_observer != null && _observers.Contains(_observer))
                _observers.Remove(_observer);
        }

        private readonly List<IObserver<string>> _observers;
        private readonly IObserver<string> _observer;
    }
}

public class KillTracker : IObserver<string>
{
    public void OnNext(string value) => Console.WriteLine($"Recorded death of {value}");
    public void OnError(Exception error) { }
    public void OnCompleted() => Console.WriteLine("Stream finished.");
}
