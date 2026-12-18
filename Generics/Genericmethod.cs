using System;

class Program
{
     static void display<T>(T data)
    {
        Console.WriteLine(data);
    }

    static void Main()
    {
        display<int>(102);
        display<string>("Pratham");
        display<double>(10.5);

    }
}