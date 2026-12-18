using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Queue q = new Queue(); // it is of non-generic type Queue so it store all type od data,so it is stored with help of object reference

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