using System;

class Program
{
    static void Main()
    {
        int[] numbers = {10,20,30}; 

        var res = numbers.Count(n=> n>10); // gives exact count of number which  satisfy given condition.
         Console.WriteLine(res);
    }

}