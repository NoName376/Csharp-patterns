namespace Csharp_patterns.Behavioral.Observer;

public static class EventObserver
{
    public static void Run()
    {
        var boss = new RaidBoss("Lich King");
        var ui = new BossUI();
        var sound = new BossSoundEffect();

        boss.OnHealthChanged += ui.UpdateHealth;
        boss.OnHealthChanged += sound.PlayDamageSound;

        Console.WriteLine("Testing Event Observer:");
        boss.TakeDamage(20);
        boss.TakeDamage(30);
    }
}

public class RaidBoss
{
    public RaidBoss(string name)
    {
        Name = name;
        Health = 100;
    }

    public event Action<int>? OnHealthChanged;

    public string Name { get; }
    public int Health { get; private set; }

    public void TakeDamage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"{Name} takes {amount} damage. Current HP: {Health}");
        
        OnHealthChanged?.Invoke(Health);
    }
}

public class BossUI
{
    public void UpdateHealth(int health)
    {
        Console.WriteLine($"Health bar updated to: {health}%");
    }
}

public class BossSoundEffect
{
    public void PlayDamageSound(int health)
    {
        Console.WriteLine("Ouch! Argh!");
    }
}
