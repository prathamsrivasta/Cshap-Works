using System;

class Parametermethod
{
    // public static void Greet(string name)
    // {
    //     Console.WriteLine($"Hello, {name}!"); // strung interpolation is used here to insert the value of the name parameter into the string
    // }

 // parametrized method with return type
    public static int square(int num)
    {
        return num * num;
    }
}

class Program
{
    static void Main()
    {

        // Parametermethod.Greet("Pratham");

        Console.WriteLine(Parametermethod.square(5)); 
        
    }
}