public class Motorcycle : Vehicle
{
    public bool IsExpensive { get; set; }

    public Motorcycle(string brand, int speed, bool isExpensive) : base(brand, speed)
    {
        IsExpensive = isExpensive;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Is expensive: {IsExpensive}");
    }
}