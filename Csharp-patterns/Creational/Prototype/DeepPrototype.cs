namespace Csharp_patterns.Creational.Prototype;

public interface IMyCloneable<T>
{
    T Clone();
}

public class Document : IMyCloneable<Document>
{
    public string Title { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();

    public Document Clone()
    {
        return new Document
        {
            Title = Title,
            Tags = new List<string>(Tags)
        };
    }

    public void Print() => Console.WriteLine($"{Title}: {string.Join(", ", Tags)}");
}

public static class PrototypeTest
{
    public static void Run()
    {
        var d1 = new Document { Title = "CV", Tags = { "C#", "SQL" } };
        var d2 = d1.Clone();
        d2.Title = "Resume";
        d2.Tags.Add("Azure");

        d1.Print();
        d2.Print();
    }
}
