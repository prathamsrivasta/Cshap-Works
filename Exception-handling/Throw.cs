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
                throw new Exception("Age must be 18 or above"); // throw helps us to generate an exception ob bases of condition
            }

            Console.WriteLine("Eligible");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}