using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 15, 20, 25, 30 };

        var result = numbers.Where(n => n > 20);

        foreach (var n in result)
        {
            Console.WriteLine(n);
        }
    }

}