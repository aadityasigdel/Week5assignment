namespace Week5;

class Program
{
    static void Main(string[] args)
    {
        //Task 1: Encapsulation
        BankAccount bankAccount = new BankAccount(1300, 12003);
        Console.WriteLine("The current Balance is  Rs " + bankAccount.Balance);
        Console.WriteLine("Your account number is Rs " + bankAccount.AccountNumber);
        Console.WriteLine('\n');
        bankAccount.Deposit(120);
        bankAccount.Withdraw(120);
        Console.WriteLine('\n');

        //Task 2: Inheritance
        Car car = new Car("Tesla", 1000, "Electric");
        car.DisplayInfo();
        Console.WriteLine('\n');

        Motorcycle motorcycle = new Motorcycle("Honda", 400, true);
        motorcycle.DisplayInfo();
        Console.WriteLine('\n');


        // Task 3: Polymorphism
        Printer printer = new Printer();
        printer.Print("Printer");
        printer.Print(2);
        printer.Print("hello", 5);

        // Nepali Teacher object
        NepaliTeacher nepaliTeacher = new NepaliTeacher();
        nepaliTeacher.Name = "Ram";
        Console.WriteLine("Name: " + nepaliTeacher.Name);
        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();

        Console.WriteLine();

        // English Teacher object
        EnglishTeacher englishTeacher = new EnglishTeacher();
        englishTeacher.Name = "John";
        Console.WriteLine("Name: " + englishTeacher.Name);
        englishTeacher.Teaching();
        englishTeacher.SalaryInfo();

        //Task 4:Abstraction
        // Car 
        CarTask4 carTask4 = new CarTask4();
        carTask4.Display();
        carTask4.StartEngine();
        carTask4.StopEngine();

        Console.WriteLine();

        // Bike 
        BikeTask4 bike = new BikeTask4();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();

        //Task 5 : OOP

        // Create ElectronicsStore
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop laptop = new Laptop("Dell", 120);
        Smartphone phone = new Smartphone("Samsung", 100.10);

        // Add devices to the store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        Console.WriteLine();

        // Show all device details
        store.ShowAllDeviceDetails();
    }
}
