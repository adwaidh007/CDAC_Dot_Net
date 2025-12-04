// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;

class LargestNumberFinder
{
    static void Main()
    {
        Console.WriteLine("=== Largest Number Finder ===\n");

        int[] numbers1 = { 10, 25, 8, 45, 33 };
        List<int> numbers2 = new List<int> { 7, 92, 15, 63, 88 };
        int[][] jaggedArray = { new int[] { 5, 12 }, new int[] { 30, 2, 45 }, new int[] { 18 } };
         
        Console.WriteLine("1. Array: "+string.Join(", ", numbers1));
        Console.WriteLine(" Largest: " + FindLargest(numbers1) + "\n");

        Console.WriteLine("2. List: " + string.Join(", ", numbers2));
        Console.WriteLine(" Largest:"+ FindLargest(numbers2) + "\n");

        Console.WriteLine("3. Jagged Array (each sub-array):");
        for(int i = 0; i < jaggedArray.Length; i++)
        {
            Console.WriteLine($" Sub-array {i+1}: {string.Join(", ", jaggedArray[i])} -> Largest: {FindLargest(jaggedArray[i])}");
        }
    }

    static T FindLargest<T>(IEnumerable<T> collection) where T : IComparable<T>
    {
        if (collection == null || !collection.Any())
            throw new ArgumentException("Collection is empty or null");

        T largest = collection.First();
        foreach (T num in collection)
        {
            if (num.CompareTo(largest) > 0)
                largest = num;
        }
        return largest;  
    }
}