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
        list.Remove(20.5); // to remove element
        list.RemoveAt(1); // to remove element from specific index
        list.Add(true);
        list.Insert(2,13.89); // to insert element just give idx value and value to insert and existing elent will shift accordingly

        foreach (var item in list) 
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(list.Contains("World")); // to find weather list have that value or not

        
    }
}