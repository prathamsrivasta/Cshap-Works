using System;

class Program
{
    static void Main()
    {
        object[] data = { 10, "Rahul", 25.5, true };

        foreach (object item in data)
        {
            Console.WriteLine(item);
        }
    }
}