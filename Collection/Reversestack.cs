using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<int> stack = new Stack<int>(); // it is of generic type so it store only specific type of data so it is Typesafe

        int[] arr={10,20,30,40,50};

        foreach(var item in arr)
        {
           stack.Push(item);
        }

        Console.WriteLine(" Reverse Sequence");

        while (stack.Count > 0) // we can also print stack normally for reverse but hum sequence ko reverse order mein nikalna chahte hain aur original Stack se elements remove bhi karna chahte hain.
        {
            Console.WriteLine(stack.Pop());
        }
    }
}