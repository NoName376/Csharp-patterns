namespace Csharp_patterns.Creational.Builder;

public static class StepBuilderTest
{
    public static void Run()
    {
        var order = StepBuilder.Start()
            .WithProduct("Book")
            .WithQuantity(2)
            .ApplyDiscount("SAVE10")
            .Build();
            
        Console.WriteLine($"Order: {order.Product} x {order.Quantity}");
    }
}

public class Order
{
    public required string Product { get; init; }
    public required int Quantity { get; init; }
    public string? DiscountCode { get; init; }
}

public interface IProductStep { IQuantityStep WithProduct(string name); }
public interface IQuantityStep { IOptionalStep WithQuantity(int count); }
public interface IOptionalStep { Order Build(); IOptionalStep ApplyDiscount(string code); }

public class StepBuilder : IProductStep, IQuantityStep, IOptionalStep
{
    private string _product = string.Empty;
    private int _quantity;
    private string? _discount;

    public static IProductStep Start() => new StepBuilder();

    public IQuantityStep WithProduct(string name) { _product = name; return this; }
    public IOptionalStep WithQuantity(int count) { _quantity = count; return this; }
    public IOptionalStep ApplyDiscount(string code) { _discount = code; return this; }

    public Order Build() => new() 
    { 
        Product = _product, 
        Quantity = _quantity, 
        DiscountCode = _discount 
    };
}
