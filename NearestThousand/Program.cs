// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter the number: ");
        int number = int.Parse(Console.ReadLine());

        int nearestThousand = ((number + 500) / 1000) * 1000;
        Console.WriteLine($"Nearest Thousand for {number} is {nearestThousand}");
    }
}