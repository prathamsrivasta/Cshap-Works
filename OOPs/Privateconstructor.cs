using System;

class Student
{
    private Student()
    {
        Console.WriteLine("Object Created");
    }

    static void Main() // private constructor only be accessed  within same class or if want to access through outside can be done with method
    {
        Student s1 = new Student(); // Error
    }
}




// class Program
// {
//     static void Main()
//     {
//         Student s1 = new Student(); // Error
//     }
// }