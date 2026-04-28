namespace Csharp_patterns.Behavioral.Observer;

public static class PushObserver
{
    public static void Run()
    {
        var weatherStation = new WeatherStation();
        var display = new MobileDisplay();

        weatherStation.Register(display);

        Console.WriteLine("Testing Push Observer:");
        weatherStation.SetMeasurements(25.5f, 65.0f);
    }
}

public interface IPushObserver
{
    public void Update(float temp, float humidity);
}

public class WeatherStation
{
    public WeatherStation()
    {
    }

    public void Register(IPushObserver observer)
    {
        _observers.Add(observer);
    }

    public void SetMeasurements(float temp, float humidity)
    {
        _temp = temp;
        _humidity = humidity;
        Notify();
    }

    private void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_temp, _humidity);
        }
    }

    private readonly List<IPushObserver> _observers = new();
    private float _temp;
    private float _humidity;
}

public class MobileDisplay : IPushObserver
{
    public void Update(float temp, float humidity)
    {
        Console.WriteLine($"Temperature: {temp}C, Humidity: {humidity}%");
    }
}
