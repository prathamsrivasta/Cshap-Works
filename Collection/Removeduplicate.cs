using System;
using System.Collections.Generic;

class Program()
{
    static void Main()
    {
        List<int> num = new List<int>{20,30,40,20,50,60,60};
        
        // foreach (var item in num)
        // {
        // Console.WriteLine(item);
        // }

        HashSet<int> set = new HashSet<int>(num); // here we store list in hashset to remove duplicate

        foreach (var obj in set)
        {
        Console.WriteLine(obj);
        }



    }
}