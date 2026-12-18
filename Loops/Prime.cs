using System;

class Palindrome
{
    static void Main()
    {
         Console.WriteLine("Enter your number");
         int num=Convert.ToInt32(Console.ReadLine());

         int count=0;
         for(int i = 1; i <= num; i++)
        {
            if (num % i == 0)
            {
                count++;
            }
        }

        if (count == 2) // a  prime number not have more then two favtors as it is divisble with 1 and itself
        {
            Console.WriteLine("it is a Prime number");
        }
        else
        {
            Console.WriteLine("Not a Prime number");

        }
         

       

    }
}