using System;

class Inkeyword
{
    static void GetNumber(in int x)
    {
        Console.WriteLine(x);
        
    }

    static void Main()
    {
        int a=10;
        GetNumber(in a);

        Console.WriteLine(a);
    }
}