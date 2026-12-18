using System;

class User
{
    static void Main()
    {
        Console.WriteLine("Hello User!"); // Displaying a message to the user
        // string name=Console.ReadLine(); 
        // int age=Convert.ToInt32(Console.ReadLine()); // // Reading user input but it return string so we use conveter  method typecasting for other datatypes
        // Console.WriteLine("Hello, " + name + "! You are " + age + " years old.");
        

        // using Parse method
        bool isValid=int.TryParse(Console.ReadLine(), out int age); // checking if the string can be converted to int

        if (isValid)
        {
            Console.WriteLine("The number is: " + age);
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
        
    }
}