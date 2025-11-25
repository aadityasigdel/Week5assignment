public class Printer
{
    public void Print(string message)
    {
        System.Console.WriteLine(message);
    }

    public void Print(int number)
    {
        System.Console.WriteLine(number);
    }

    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            System.Console.WriteLine(message);
        }
    }
}