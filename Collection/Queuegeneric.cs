using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<int> q = new Queue<int>();// it is of generic type Queue, so it store only specific type of data so it is Typesafe

        stack.Push(10);

        q.Enqueue(10);
        q.Enqueue(20);
        q.Enqueue(30);
        q.Enqueue(50);


        foreach(object item in q)
        {
            Console.WriteLine(item);
        }

        // Console.WriteLine(q.Dequeue()); // to remove element from top
        // Console.WriteLine(q.Peek()); // to find element at top
         Console.WriteLine(q.Count);

    }
}