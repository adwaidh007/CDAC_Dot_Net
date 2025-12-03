// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the Height in inches :");
        double inches = double.Parse(Console.ReadLine());

        double cm = inches * 2.54;
        if(inches < 150)
        {
            Console.WriteLine("Category: Short");
        }
        else if(inches <= 170)
        {
            Console.WriteLine("Category: Average");
        }
        else
        {
            Console.WriteLine("Category: Tall");
        }

        Console.WriteLine($"Height: {inches:F1} inches = {cm:F1} cm");
        Console.WriteLine("$Category: {category}");
    }
}