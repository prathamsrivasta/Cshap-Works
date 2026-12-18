using System;

class Defaultconstructor
{
    public Defaultconstructor()
    {
        Console.WriteLine("it is a Defaultconstructor");
    }
}

class Program
{
    static void Main()
    {
        Defaultconstructor obj= new Defaultconstructor();
    }
}