using System;
using System.Collections.Generic;

// ------------------------------
// TASK 1: Encapsulation
// ------------------------------
class BankAccount
{
    private string accountNumber;
    private double balance;

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
            else
                Console.WriteLine("Balance cannot be negative or zero.");
        }
    }

    public BankAccount(string accNo, double initialBalance)
    {
        accountNumber = accNo;
        Balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount.");
        }
    }
}

// ------------------------------
// TASK 2: Inheritance
// ------------------------------
class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public void Start() => Console.WriteLine("Vehicle started.");
    public void Stop() => Console.WriteLine("Vehicle stopped.");

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }
}

class Car : Vehicle
{
    public int Seats { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: {Seats}");
    }
}

class Motorcycle : Vehicle
{
    public string Type { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Type: {Type}");
    }
}

// ------------------------------
// TASK 3A: Polymorphism (Method Overloading)
// ------------------------------
class Printer
{
    public void Print(string message)
    {
        Console.WriteLine("Message: " + message);
    }

    public void Print(int number)
    {
        Console.WriteLine("Number: " + number);
    }

    public void Print(string message, int count)
    {
        Console.WriteLine($"Message: {message}, Count: {count}");
    }
}

// ------------------------------
// TASK 3B: Polymorphism (Method Overriding)
// ------------------------------
class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    public void SalaryInfo()
    {
        Console.WriteLine("Salary cannot be overridden.");
    }
}

class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali.");
    }
}

class EnglishTeacher : Teacher
{
    // No override required
}

// ------------------------------
// TASK 4: Abstraction
// ------------------------------
abstract class AbsVehicle
{
    public abstract void StartEngine();
    public abstract void StopEngine();

    public void Display()
    {
        Console.WriteLine("This is a vehicle.");
    }
}

class AbsCar : AbsVehicle
{
    public override void StartEngine() => Console.WriteLine("Car engine started.");
    public override void StopEngine() => Console.WriteLine("Car engine stopped.");
}

class AbsBike : AbsVehicle
{
    public override void StartEngine() => Console.WriteLine("Bike engine started.");
    public override void StopEngine() => Console.WriteLine("Bike engine stopped.");
}

// ------------------------------
// TASK 5: OOP - Electronics Store
// ------------------------------
abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public string Brand
    {
        get => brand;
        set => brand = value;
    }

    public double Price
    {
        get => price;
        set => price = value;
    }

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }

    public abstract void ShowInfo();
}

class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop: Brand = {Brand}, Price = {Price}");
    }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery turned on.");
    }
}

class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone: Brand = {Brand}, Price = {Price}");
    }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }
}

class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
    }

    public void ShowAllDeviceDetails()
    {
        foreach (var d in devices)
        {
            d.ShowInfo();

            if (d is Laptop l)
                l.TurnOnBattery();

            if (d is Smartphone s)
                s.EnableCamera();

            Console.WriteLine();
        }
    }
}

// ------------------------------
// MAIN PROGRAM
// ------------------------------
class Program
{
    static void Main()
    {
        Console.WriteLine("=== TASK 1 ===");
        BankAccount acc = new BankAccount("ACC123", 500);
        Console.WriteLine($"Account number: {acc.AccountNumber}");
        acc.Deposit(200);
        acc.Withdraw(100);
        Console.WriteLine($"Remaining Balance: {acc.Balance}\n");

        Console.WriteLine("=== TASK 2 ===");
        Car car = new Car { Brand = "Toyota", Speed = 120, Seats = 5 };
        Motorcycle bike = new Motorcycle { Brand = "Honda", Speed = 80, Type = "Sport" };
        car.Start(); car.DisplayInfo(); car.Stop();
        bike.Start(); bike.DisplayInfo(); bike.Stop();
        Console.WriteLine();

        Console.WriteLine("=== TASK 3A ===");
        Printer p = new Printer();
        p.Print("Hello");
        p.Print(123);
        p.Print("Hello", 3);
        Console.WriteLine();

        Console.WriteLine("=== TASK 3B ===");
        Teacher t1 = new NepaliTeacher();
        Teacher t2 = new EnglishTeacher();
        t1.Teaching(); t1.SalaryInfo();
        t2.Teaching(); t2.SalaryInfo();
        Console.WriteLine();

        Console.WriteLine("=== TASK 4 ===");
        AbsVehicle c = new AbsCar();
        AbsVehicle b = new AbsBike();
        c.Display(); c.StartEngine(); c.StopEngine();
        b.Display(); b.StartEngine(); b.StopEngine();
        Console.WriteLine();

        Console.WriteLine("=== TASK 5 ===");
        ElectronicsStore store = new ElectronicsStore();
        Laptop laptop = new Laptop("Dell", 1200);
        Smartphone phone = new Smartphone("Samsung", 900);

        store.AddDevice(laptop);
        store.AddDevice(phone);

        store.ShowAllDeviceDetails();
    }
}
