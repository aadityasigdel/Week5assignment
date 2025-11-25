public class Car : Vehicle
{
    public String Type { get; set; }

    public Car(string brand, int speed, String type) : base(brand, speed)
    {
        Type = type;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"The car is : {Type} car");
    }
}

