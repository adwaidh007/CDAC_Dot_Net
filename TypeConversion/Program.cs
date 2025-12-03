// See https://aka.ms/new-console-template for more information
using System;
class TypeConverter
{
    static void Main()
    {
        Console.WriteLine("=== C# Type Conversion Demo ===\n");

        int intNum = 100;
        double doubleNum = intNum;
        Console.WriteLine($"int {intNum} -> double {doubleNum}");


        double pi = 3.14159;
        int intPi = (int)pi;
        Console.WriteLine($"double {pi} -> int {intPi}");

        string strNum = "42";
        int parsedInt = int.Parse(strNum);
        Console.WriteLine($"string '{strNum}' -> int {parsedInt}");

        int numToStr = 123;
        string strResult = numToStr.ToString();
        Console.WriteLine($"int {numToStr} -> string '{strResult}'");


        Console.Write("Enter a number: ");
        if(int.TryParse(Console.ReadLine(),out int userNum))
        {
            Console.WriteLine($"User input -> int: {userNum}");
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }
}