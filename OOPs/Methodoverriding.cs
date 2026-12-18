using System;

class Animal
{
    public virtual void Sound()
    {
        Console.WriteLine("Animal makes sound");
    }

    // public  virtual void  Leg()
    // {
    //     Console.WriteLine("Animal has 4 legs");
    // }
}

class Dog : Animal
{
    public override void Sound()
    {
        base.Sound();
        Console.WriteLine("Dog barks");
    }

    //   public  void Leg() // without override keyword we just created a new method rather then overriding existing method
    // {
    //     Console.WriteLine("Dog has 4 legs");
    // }
}

class Cat : Animal
{
    public override void Sound()
    {
        base.Sound(); // to call parent class method
        Console.WriteLine("Cat meows");
    }
}

class Program
{
    static void Main()
    {
        Dog d = new Dog();
        Cat c = new Cat();

        d.Sound();
        // d.Leg();

        c.Sound();
    }
}