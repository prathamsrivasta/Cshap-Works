using System;

class Outkeyword
{
    static void GetNumber(out int x)
    {
        x = 50; // it is compulsary to assign value in method
    }

    static void Main()
    {
        int a;
        GetNumber(out a);

        Console.WriteLine(a);
    }
}