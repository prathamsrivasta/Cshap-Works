using System;

class Program
{
    static void Swapval<T>(ref T a, ref T b)
    {
        T temp=a;
        a=b;
        b=temp;
    }

    static void Main()
    {

        int x=10;
        int y=20;

        Swapval(ref x, ref y);

        Console.WriteLine("Value after swap");

        Console.WriteLine(x);
        Console.WriteLine(y);

        string first = "Hello";
        string second = "World";

        Swapval(ref first, ref second);

        Console.WriteLine(first);
        Console.WriteLine(second);

        
    }


}