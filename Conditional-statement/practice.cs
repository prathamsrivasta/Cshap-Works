// write a program to show if a number is even then find square of the number and if it is odd then find cube of the number
using System;

class Practice
{
    static void Main()
    {
       
        Console.WriteLine("Enter a number:");
        int num=Convert.ToInt32(Console.ReadLine());

        if (num % 2 == 0)
        {
            int sq=num*num;
            Console.WriteLine("The number is even and its square is: " + sq);
        }
        else
        {
            int cube=num*num*num;
            Console.WriteLine("The number is odd and its cube is: " + cube);
        }
    }
}