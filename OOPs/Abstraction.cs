using System;

abstract class Animal
{
    // Abstract method
    public abstract void Sound();

    // Normal method
    public void Eat()
    {
        Console.WriteLine("Animal is eating");
    }
}

class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Dog barks");
    }
}

class Program
{
    static void Main()
    {
        Dog d = new Dog();

        d.Sound();
        d.Eat();
    }
}