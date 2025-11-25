public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now ON.");
    }

    // Override ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Information:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price}");
    }
}
