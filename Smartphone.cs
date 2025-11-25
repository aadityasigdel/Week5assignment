public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }

    // Override ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Information:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: ${Price}");
    }
}
