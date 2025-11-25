public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public virtual void Start()
    {
        Console.WriteLine($"{Brand} vehicle start");
    }

    public virtual void Stop()
    {
        Console.WriteLine($"{Brand} vehicle stop");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"The vehicle brand: {Brand}.\nThe current speed: {Speed}");
    }
}
