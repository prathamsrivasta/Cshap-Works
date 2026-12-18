using System;


// so in protected access specifier wecan access method and variable from same class or from derived class not outside that
class Animal
{
    protected string name="Dog";
    protected void sound()
    {
        Console.WriteLine("he is barking");
    }
}

class Dog : Animal
{
    public void Display()
    {
        Console.WriteLine(name);
        sound();
    }
}

class Program
{
    static void Main()
    {
        Dog obj =new Dog();
        obj.Display();
    }
}