using System;

class Program
{
    static void Main()
    {
        int[] numbers = {10,20,30}; 

        // var res = numbers.First(n=> n>15); // give first matching value according to condition, if not then throws exception
        var res = numbers.FirstOrDefault(n=> n>30); // give first matching value according to condition, if not then give default value 0
         Console.WriteLine(res);
    }

}