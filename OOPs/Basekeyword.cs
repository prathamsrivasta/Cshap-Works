// using System;
//  // constructor
// class Animal
// {
//     public Animal()
//     {
//         Console.WriteLine("Animal constructor");
//     }
// }

// class Dog : Animal
// {
//     public Dog():base() // so base keyword helps us to call constructor of parent class from derived class
//     {

//         Console.WriteLine("Dog constructor");
//     }
// }
// class Program
// {
//     static void Main()
//     {
//         Dog d = new Dog();
        
//     }
// }


// method

using System;

class Animal
{
    public void Sound()
    {
        Console.WriteLine("Animal makes sound");
    }
}

class Dog : Animal
{
    public void Sound()
    {
        Console.WriteLine("Dog barks");
    }

    public void Display()
    {
        base.Sound(); // Parent method
        Sound();      // Child method
    }
}

class Program
{
    static void Main()
    {
        Dog d = new Dog();
        d.Display();
    }
}