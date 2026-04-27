using System.Collections.Concurrent;

namespace Csharp_patterns.Creational.ObjectPool;

public class PooledItem
{
    public Guid Id { get; } = Guid.NewGuid();
    public void Reset() => Console.WriteLine($"Resetting {Id}");
}

public class SimpleObjectPool<T> where T : new()
{
    private readonly ConcurrentBag<T> _items = new();

    public T Get() => _items.TryTake(out var item) ? item : new T();

    public void Return(T item) => _items.Add(item);
}

public static class ObjectPoolTest
{
    public static void Run()
    {
        var pool = new SimpleObjectPool<PooledItem>();
        var item = pool.Get();
        Console.WriteLine($"Got: {item.Id}");
        pool.Return(item);
    }
}
