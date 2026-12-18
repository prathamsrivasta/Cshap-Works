using System;

class Program
{
    static void Main()
    {
        int[] numbers = {10,20,30}; 

        var res = numbers.Any(n=> n>35); // expects atleast one matching value according to condition. and return true or false
         Console.WriteLine(res);
    }

}