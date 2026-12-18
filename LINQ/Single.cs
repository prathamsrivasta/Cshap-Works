using System;

class Program
{
    static void Main()
    {
        int[] numbers = {10,20,30}; 

        var res = numbers.Single(n=>n<20 ); // expects exact one matching value according to condition, if not then throws exception
        // var res = numbers.SingleOrDefault(n=> n<10); // expects exact one matching value according to condition, if not then give default value 0
         Console.WriteLine(res);
    }

}