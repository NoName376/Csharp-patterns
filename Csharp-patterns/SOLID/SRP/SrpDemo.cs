namespace Csharp_patterns.SOLID.SRP;

using System;

public static class SrpDemo
{
    public static void Run()
    {
        var bad = new BadHero();
        bad.LevelUp();

        var log = new HeroLogger();
        var db = new HeroDb();
        var good = new Hero(log, db);
        good.LevelUp();
    }
}

public class BadHero
{
    public BadHero() { }

    public void LevelUp()
    {
        Console.WriteLine("Leveling up");
        Console.WriteLine("Logging to file");
        Console.WriteLine("Saving to DB");
    }
}

public class Hero
{
    public Hero(HeroLogger logger, HeroDb db)
    {
        _logger = logger;
        _db = db;
    }

    public void LevelUp()
    {
        _logger.Info("Level up");
        _db.Save();
    }

    private readonly HeroLogger _logger;
    private readonly HeroDb _db;
}

public class HeroLogger
{
    public void Info(string msg)
        => Console.WriteLine(msg);
}

public class HeroDb
{
    public void Save()
        => Console.WriteLine("Saved");
}
