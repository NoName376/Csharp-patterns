namespace Csharp_patterns.Creational.Builder;

public static class FluentBuilderTest
{
    public static void Run()
    {
        var email = new EmailBuilder()
            .SendTo("admin@test.com")
            .Header("Alert")
            .Build();
        Console.WriteLine(email);
    }
}

public class Email
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    public override string ToString() => $"To: {To}, Sub: {Subject}";
}

public class EmailBuilder
{
    private readonly Email _email = new();

    public EmailBuilder SendTo(string to)
    {
        _email.To = to;
        return this;
    }

    public EmailBuilder Header(string sub)
    {
        _email.Subject = sub;
        return this;
    }

    public Email Build() => _email;
}