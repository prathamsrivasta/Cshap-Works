using System;

class Evenandodd
{
    public static void Check(int num)
    {
        if (num % 2 == 0)
        {
            Console.WriteLine($"{num} is even");
        }
        else
        {
            Console.WriteLine($"{num} is odd");
        }
    }
}

class Program
{
    static void Main()
    {
        Evenandodd.Check(5); // Output: 5 is odd
        Evenandodd.Check(8); // Output: 8 is even
    }
}