namespace Csharp_patterns.Behavioral.Visitor;

public static class DynamicVisitor
{
    public static void Run()
    {
        var world = new object[] { new Forest(), new Mountain(), new City() };
        var renderer = new MapRenderer();

        foreach (var zone in world)
        {
            renderer.Draw(zone);
        }
    }
}

public class Forest { }
public class Mountain { }
public class City { }

public class MapRenderer
{
    public MapRenderer()
    {
    }

    public void Draw(object element)
    {
        try
        {
            Render((dynamic)element);
        }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            Console.WriteLine("No render method for this type.");
        }
    }

    private void Render(Forest f)
        => Console.WriteLine("Drawing forest");

    private void Render(Mountain m)
        => Console.WriteLine("Drawing mountain");

    private void Render(City c)
        => Console.WriteLine("Drawing city");
}
