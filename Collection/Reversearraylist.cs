using System;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList list = new ArrayList();
        list.Add(5);
        list.Add(10);
        list.Add("Hello");
        list.Add(20.5);
        list.Add(true);


        list.Reverse(); // reverse function is used to reverse Arraylist

        foreach (var item in list) 
        {
            Console.WriteLine(item);
        }


        
    }
}