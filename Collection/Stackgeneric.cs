using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<int> stack = new Stack<int>(); // it is of generic type so it store only specific type of data so it is Typesafe

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        foreach (int item in stack)
        {
            Console.WriteLine(item);
        }
    }
}