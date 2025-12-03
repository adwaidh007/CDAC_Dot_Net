// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        double radius = 3.14;
        double area = Math.PI * radius * radius;
        Console.WriteLine($"Area of circle with radius {radius} is {area:F2}");
    }
}
