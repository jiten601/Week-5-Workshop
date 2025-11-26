using Week_5_Workshop.OOP;
using Week_5_Workshop.Encapsulation;
using Week_5_Workshop.Inheritance;
using Week_5_Workshop.PolymorphimsOverriding;
using Week_5_Workshop.PolymorphismOverloading;
using Week_5_Workshop.Abstraction;
class Program
{
    static void Main()
    {
        //Task-1:Encapsulation
        Console.WriteLine("===Task-1:Encapsulation===\n");
        BankAccount acc = new BankAccount("ACC1001", 5000);
        Console.WriteLine("Account Number: " + acc.AccountNumber);

        acc.Deposit(2000);
        acc.Withdraw(1500);

        Console.WriteLine("Remaining Balance: " + acc.Balance);

        //Task-2: Inheritance
        Console.WriteLine("\n===Task-2:Inheritance===\n");
        Car c = new Car { Brand = "Toyota", Speed = 120, Seats = 5 };
        Motorcycle m = new Motorcycle { Brand = "Honda", Speed = 90, Type = "Sport" };

        c.Start();
        c.DisplayInfo();
        c.Stop();

        m.Start();
        m.DisplayInfo();
        m.Stop();

        //Task-3:Overriding 
        Console.WriteLine("\n===Task-3:Polymorphism-Overriding===\n");
        Printer p = new Printer();
        p.Print("Hello");
        p.Print(100);
        p.Print("Repeat", 3);

        //Task-3:Overloading
        Console.WriteLine("\n===Task-3:Polymorphism-Overloading===\n");
        NepaliTeacher nt = new NepaliTeacher();
        nt.Teaching();
        nt.SalaryInfo();

        EnglishTeacher et = new EnglishTeacher();
        et.Teaching();
        et.SalaryInfo();

        //Task-4: Abstraction
        Console.WriteLine("\n===Task-4:Abstraction===\n");
        CarAbs task4Car = new CarAbs();
        Bike task4Bike = new Bike();

        Console.WriteLine("=== Task 4 Output ===");

        task4Car.Display();
        task4Car.StartEngine();
        task4Car.StopEngine();

        Console.WriteLine();

        task4Bike.Display();
        task4Bike.StartEngine();
        task4Bike.StopEngine();



        //Task-5: OOP
        Console.WriteLine("\n===Task-5:OOP Concepts Summary===\n");
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 95000);
        Smartphone phone = new Smartphone("Samsung", 55000);

        store.AddDevice(laptop);
        store.AddDevice(phone);

        store.ShowAllDeviceDetails();
    }
}