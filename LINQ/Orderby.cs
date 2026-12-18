using System;

class Program
{
    static void Main()
    {
        // int[] numbers = {40,30,20,10 }; 
        int[] numbers = {10,20,30,40 }; 


        // var res = numbers.OrderBy(n=>n); // sort data in ascending order
        var res = numbers.OrderByDescending(n=>n); // sort data in Descending order
        

        foreach (var n in res)
        {
            Console.WriteLine(n);
        }
    }

}