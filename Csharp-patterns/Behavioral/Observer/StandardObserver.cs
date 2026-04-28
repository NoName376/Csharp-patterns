using System;
using System.Collections.Generic;

namespace Csharp_patterns.Behavioral.Observer;

public static class StandardObserver
{
    public static void Run()
    {
        var unit = new ObserverUnit();
        using var healthBar = new HealthBar(unit);
        
        unit.TakeDamage(20);
        unit.TakeDamage(50);
    }
}

public class HealthBar : IObserver, IDisposable
{
    public HealthBar(ObserverUnit unit)
    {
        Unit = unit;
        Unit.Register(this);
        
        RefreshHealthBar();
    }
    public void Dispose()
        => Unit.Unregister(this);

    private void RefreshHealthBar()
        => HealthView = Unit.Health;

    public void Update(ISubject? subject)
    {
        if (subject is ObserverUnit)
        {
            RefreshHealthBar();
        }
        else
        {
            throw new ArgumentException("The subject is not a unit");
        }
    }

    public float HealthView { get; private set; }
    public ObserverUnit Unit { get; private set; }
}

public class ObserverUnit : ISubject
{
    public const float MaxHealth = 100;
    private readonly List<IObserver> _observers = new();
    
    public ObserverUnit()
    {
        Health = MaxHealth;
    }
    
    public float Health { get; private set; }

    public void TakeDamage(float amount)
    {
        if (amount < 0) 
            throw new ArgumentException("Damage amount cannot be negative");

        Health = Math.Max(0, Health - amount);
        Notify();
    }
    
    public void Register(IObserver observer) 
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);    
    }

    public void Unregister(IObserver observer)
        => _observers.Remove(observer);

    public void Notify() 
        => _observers.ForEach(o => o.Update(this));
}

public interface ISubject
{
    public void Register(IObserver observer);
    public void Unregister(IObserver observer);
    public void Notify();
}

public interface IObserver
{
    public void Update(ISubject? subject);
}
