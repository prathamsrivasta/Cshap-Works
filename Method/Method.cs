using System;

// here Greet and Main are both static and methods of the same class, so Greet can be called directly from Main
// class Method

// {
//     static void Greet()
//     {
//         Console.WriteLine("Hello, World!");
//     }

//     static void Main() 
//     {
//         Greet();
//     }
// }


// so here greet and main are both static methods of different classes, so greet can be called from main using the class name
class Method{
   public static void Greet() // here we have to make the method public so that it can be accessed from another class
    {                         //because by default methods are private and can only be accessed within the same class
        Console.WriteLine("Hello, World!");
    }
}

class Program
{
    static void Main() 
    {
        Method.Greet();
    }
}