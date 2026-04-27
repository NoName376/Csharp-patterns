namespace Csharp_patterns.Creational.Builder;

public static class RecursiveBuilderTest
{
    public static void Run()
    {
        var emp = new FinalBuilder()
            .Called("Name")
            .WorksAs("CEO")
            .Build();
        
        Console.WriteLine($"{emp.Name} is {emp.Position}");
    }
}

public class Employee
{
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
}

public abstract class EmployeeBuilder<T> where T : EmployeeBuilder<T>
{
    protected Employee Employee = new();

    public T Called(string name)
    {
        Employee.Name = name;
        return (T)this;
    }

    public Employee Build() => Employee;
}

public class EmployeeInfoBuilder<T> : EmployeeBuilder<T> where T : EmployeeInfoBuilder<T>
{
    public T WorksAs(string pos)
    {
        Employee.Position = pos;
        return (T)this;
    }
}

public class FinalBuilder : EmployeeInfoBuilder<FinalBuilder> { }
