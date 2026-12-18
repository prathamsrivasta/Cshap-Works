using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        numbers.Add(30);
        numbers.Add(10);
        numbers.Add(20);

        // Add multiple elements
        numbers.AddRange(new int[] { 40, 50 });

        // Insert at index 1
        numbers.Insert(1, 15);

        // Remove value
        numbers.Remove(50);

        // Remove using index
        numbers.RemoveAt(0);

        // Sort
        // numbers.Sort();

        //Reverse
        numbers.Reverse();

        foreach (int item in numbers)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Count: " + numbers.Count);
        Console.WriteLine("Contains 20: " + numbers.Contains(20));
    }
}