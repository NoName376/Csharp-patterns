namespace Csharp_patterns.Creational.Builder;

public static class ClassicBuilderTest
{
    public static void Run()
    {
        var builder = new GamingComputerBuilder();
        new Director().Construct(builder);
        Console.WriteLine(builder.GetResult());
    }
}


public class Computer
{
    public string Cpu { get; set; } = string.Empty;
    public string Ram { get; set; } = string.Empty;
    public string Gpu { get; set; } = string.Empty;

    public override string ToString() => $"PC: {Cpu}, {Ram}, {Gpu}";
}

public interface IComputerBuilder
{
    void SetCpu();
    void SetRam();
    void SetGpu();
    Computer GetResult();
}

public class GamingComputerBuilder : IComputerBuilder
{
    private Computer _pc = new();
    public void SetCpu() => _pc.Cpu = "i9";
    public void SetRam() => _pc.Ram = "64GB";
    public void SetGpu() => _pc.Gpu = "RTX 4090";
    public Computer GetResult() => _pc;
}

public class Director
{
    public void Construct(IComputerBuilder builder)
    {
        builder.SetCpu();
        builder.SetRam();
        builder.SetGpu();
    }
}