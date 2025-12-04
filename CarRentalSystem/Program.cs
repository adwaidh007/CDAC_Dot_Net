// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

class Car
{
    public string Make { get; set; }
    public string Model { get; set; }
    public double RentalPricePerDay { get; set; }
    public bool IsAvailable { get; set; }

    public Car(string make, string model, double price)
    {
        Make = make;
        Model = model;
        RentalPricePerDay = price;
        IsAvailable = true;
    }

    public override string ToString()
    {
        return $"[{Make} {Model}] ${RentalPricePerDay:F2}/day - {(IsAvailable ? "Available" : "Rented")}";
    }
}

class CarRentalAgency
{
    private List<Car> cars = new List<Car>();

    public CarRentalAgency()
    {
        cars.Add(new Car("Toyota", "Camry", 45.00));
        cars.Add(new Car("Honda", "Civic", 40.00));
        cars.Add(new Car("Ford", "Mustang", 75.00));
        cars.Add(new Car("BMW", "3 Series", 90.00));
    }

    static void Main()
    {
        CarRentalAgency agency = new CarRentalAgency();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== Car Rental Agency ===\n");
            agency.DisplayInventory();

            Console.WriteLine("\n1. Rent Car | 2. Return Car | 3. Exit");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    agency.RentCar();   // matches method name
                    break;
                case "2":
                    agency.ReturnCar();
                    break;
                case "3":
                    running = false;
                    break;
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    public void DisplayInventory()
    {
        Console.WriteLine("Available Cars:");
        for (int i = 0; i < cars.Count; i++)
        {
            if (cars[i].IsAvailable)
                Console.WriteLine($"{i + 1}. {cars[i]}");
        }
    }

    public void RentCar()   // fixed name and closed correctly
    {
        Console.Write("Select car number: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= cars.Count)
        {
            index--;
            if (cars[index].IsAvailable)
            {
                cars[index].IsAvailable = false;
                Console.WriteLine($"\nRented {cars[index].Make} {cars[index].Model}");
                Console.WriteLine($"Daily rate: ${cars[index].RentalPricePerDay:F2}");
            }
            else
            {
                Console.WriteLine("Car not available!");
            }
        }
        else
        {
            Console.WriteLine("Invalid selection!");
        }
    }

    public void ReturnCar()
    {
        Console.Write("Enter car model to return: ");
        string model = Console.ReadLine().ToLower();

        foreach (Car car in cars)
        {
            if (car.Model.ToLower().Contains(model) && !car.IsAvailable)
            {
                car.IsAvailable = true;
                Console.WriteLine($"\nReturned {car.Make} {car.Model}");
                return;
            }
        }
        Console.WriteLine("Car not found or already available!");
    }
}

