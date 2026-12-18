using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 1,2,3,4 }; 

        var res = numbers.Select(n=> n * 2); // transform element

        foreach (var n in res)
        {
            Console.WriteLine(n);
        }
    }

}