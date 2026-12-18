using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        SortedList<int,string> emp=new SortedList<int,string>();
        emp.Add(101, "Rahul");
        emp.Add(102, "Jane");
        emp.Add(103, "Zane");
        emp.Add(104, "Rohit");
        // emp.Remove(103); // to remove value we have to pass key
        // emp[103]="Pratham"; // Existing key ke through value assign karoge toh update hoti hai. New key ke through assign karoge toh new entry add hoti hai.

        foreach(var item in emp)
        {
            Console.WriteLine(item);
        }

        // Console.WriteLine(emp.Count); // Returns the total number of key-value pairs.

        // Console.WriteLine(emp.ContainsKey(102)); //  searching a key
        // Console.WriteLine(emp.ContainsValue("Zain")); // searching a value
        // Console.WriteLine(emp.GetKey(1)); //Access element using index
        Console.WriteLine(emp.GetValueAtIndex(0));  	// Returns value at index
        

    }
}