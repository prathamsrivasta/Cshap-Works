using System;

class Methodoverloading
{
    public static int add(int a, int b)
    {
        return a + b;
    }

    public static int add(int a, int b, int c)
    {
        return a + b + c;
    }

    public static double add(double a, double b)
    {
        return a + b;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Methodoverloading.add(2, 3)); // calls the first add method
        Console.WriteLine(Methodoverloading.add(2, 3, 4)); // calls the second add method
        Console.WriteLine(Methodoverloading.add(2.5, 3.5)); // calls the third add method
    }
}