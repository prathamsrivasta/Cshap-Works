using System;

sealed class Animal
{
    public void Sound()
    {
        Console.WriteLine("Animal makes sound");
    }
}

class Dog : Animal  // Error
{
    
}

class Program
{
    static void Main()
    {
        Animal a = new Animal();
        a.Sound();
    }
}