using System;

class Program
{
    static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0) // we didnt use a>b because it dont support string so we justed use compare()
        {
            return a;
        }
        else
        {
            return b;
        }
    }

    static void Main()
    {
        Console.WriteLine(FindMax(10, 20));
        Console.WriteLine(FindMax(50.5, 30.5));
        Console.WriteLine(FindMax("Apple", "Banana"));
    }
}