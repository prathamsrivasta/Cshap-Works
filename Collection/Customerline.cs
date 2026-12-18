using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<string> q = new Queue<string>(); // it is of non-generic type Queue so it store all type od data,so it is stored with help of object reference

        q.Enqueue("Aman");
        q.Enqueue("Jack");
        q.Enqueue("Shubham");
        q.Enqueue("Ansh");


        Console.WriteLine(" Customer Being Served - " + q.Dequeue());
        Console.WriteLine(" Customer on line - " + q.Peek());

        Console.WriteLine(" Remaining Customer :- ");

        foreach(var item in q)
        {
            Console.WriteLine(item);
        }



     
    }
}