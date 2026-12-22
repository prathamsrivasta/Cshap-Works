using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] name = { "Ram", "Aman", "Raj", "Rahul", "Priya", "Rohit" };

        var res=name.GroupBy(n=>n.Length);


        foreach(var group in res)
        {
            Console.WriteLine("Length: " + group.Key );

            foreach(var item in group)
            {
                 Console.WriteLine(item);

            }
        }

    }
}