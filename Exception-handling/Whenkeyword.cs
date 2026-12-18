using System;

class Program
{
    static void Main()
    {
        int age = 16;

        try
        {
            if (age < 18)
            {
                throw new Exception("Invalid age");
            }
        }
        catch (Exception ex) when (age < 18) // ex is a variable to store error message
        {
            Console.WriteLine(ex.Message);
        }
    }
}