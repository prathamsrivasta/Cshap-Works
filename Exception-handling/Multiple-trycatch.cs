
using System;

using System;

class Program
{
    static void Main()
    {
        try
        {
            int number = int.Parse("abcd");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid format");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Number is too large");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
}