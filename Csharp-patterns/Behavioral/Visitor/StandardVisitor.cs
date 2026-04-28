using System;
using System.Collections.Generic;

namespace Csharp_patterns.Behavioral.Visitor;

public static class StandardVisitor
{
    public static void Run()
    {
        var shapes = new List<IVisitorShape>
        {
            new VisitorCircle(5),
            new VisitorRectangle(4, 6),
            new VisitorCircle(2)
        };

        var areaCalculator = new AreaCalculator();
        
        foreach (var shape in shapes)
        {
            shape.Accept(areaCalculator);
        }

        Console.WriteLine($"Total Area: {areaCalculator.TotalArea:F2}");
    }
}

public interface IVisitorShape
{
    public void Accept(IShapeVisitor visitor);
}

public class VisitorCircle : IVisitorShape
{
    public double Radius { get; }

    public VisitorCircle(double radius)
    {
        Radius = radius;
    }

    public void Accept(IShapeVisitor visitor)
        => visitor.VisitCircle(this);
}

public class VisitorRectangle : IVisitorShape
{
    public double Width { get; }
    public double Height { get; }

    public VisitorRectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void Accept(IShapeVisitor visitor)
        => visitor.VisitRectangle(this);
}

public interface IShapeVisitor
{
    public void VisitCircle(VisitorCircle circle);
    public void VisitRectangle(VisitorRectangle rectangle);
}

public class AreaCalculator : IShapeVisitor
{
    public double TotalArea { get; private set; }

    public void VisitCircle(VisitorCircle circle)
    {
        double area = Math.PI * Math.Pow(circle.Radius, 2);
        Console.WriteLine($"Circle area: {area:F2}");
        TotalArea += area;
    }

    public void VisitRectangle(VisitorRectangle rectangle)
    {
        double area = rectangle.Width * rectangle.Height;
        Console.WriteLine($"Rectangle area: {area:F2}");
        TotalArea += area;
    }
}
