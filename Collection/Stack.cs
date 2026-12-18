using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Stack stack=new Stack(); // it is non generic stack so ,it is not type specific so we can store any type of data together in it

        stack.Push(10);
        stack.Push("Hello");
        stack.Push(20.8);
        stack.Push(1);

        stack.Pop(); // 	Remove and return top element

        foreach (object item in stack)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(stack.Peek()); //Return top element without removing
        Console.WriteLine(stack.Count); // it shows Total elements in a stack

    }
}