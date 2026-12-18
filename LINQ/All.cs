using System;

class Program
{
    static void Main()
    {
        int[] numbers = {10,20,30}; 

        var res = numbers.All(n=> n>5); // check weather all values satisfy given condition. and return true or false
         Console.WriteLine(res);
    }

}