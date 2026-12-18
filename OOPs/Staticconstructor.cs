using System;

class Staticconstructor

{   
     static Staticconstructor() // it is attach to the class ,so always called first but once and no need to create any object for it
    {
        Console.WriteLine("it is a Staticconstructor");
    }
    
    public Staticconstructor() 
    {
        Console.WriteLine("it is a normalconstructor");
    }
}

class Program
{
    static void Main()
    {
        Staticconstructor obj= new Staticconstructor();
        Staticconstructor obj2= new Staticconstructor();

    }
}