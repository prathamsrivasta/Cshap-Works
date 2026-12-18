using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int,string> emp=new Dictionary<int,string>();
        emp.Add(101, "Rahul");
        emp.Add(102, "Jane");
        emp.Add(103, "Zane");
        emp.Add(104, "Rohit");
        // emp.Remove(103); // to remove value we have to pass key

        foreach(var item in emp)
        {
            Console.WriteLine(item);
        }

        // Console.WriteLine(emp.Count); // Returns the total number of key-value pairs.

        // Console.WriteLine(emp.ContainsKey(102)); //  searching a key
        // Console.WriteLine(emp.ContainsValue("Zain")); // searching a value

    }
}