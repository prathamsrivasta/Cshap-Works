using System;

class Program
{
    static void Main()
    {
        int[] num = {10,20,30,20,10}; 

        var res = num.Distinct(); // Remove duplicates
    
        foreach(var n in res)
        {
            Console.WriteLine(n);
        }
    }






}