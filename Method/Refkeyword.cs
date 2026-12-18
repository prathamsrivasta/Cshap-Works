using System;

class Refkeyword
{
    static void Change(ref int x) // The ref keyword is used to pass the argument by reference, allowing the method to modify the original variable's value
    {
        x = x+100; // The value of x is changed to 100, which will also change the value of a in the Main method
        // Console.WriteLine(x); //it is not compulsary to assign val inside method
    }

    static void Main()
    {
        int a = 10;

        Change(ref a);

        Console.WriteLine(a);
    }
}