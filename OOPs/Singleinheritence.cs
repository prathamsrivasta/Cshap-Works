using System;


// so in protected access specifier wecan access method and variable from same class or from derived class not outside that
class Animal
{
    public void sound()
    {
        Console.WriteLine("he is barking");
    }
}

class Dog : Animal
{
    public void Eat()
    {
        Console.WriteLine("dog is eating Pedegree");
    }
}

class Program
{
    static void Main()
    {
        Dog obj =new Dog();
        obj.sound();
        obj.Eat();
    }
}