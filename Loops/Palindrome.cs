using System;

class Palindrome
{
    static void Main()
    {
         Console.WriteLine("Enter your number");
         int a=Convert.ToInt32(Console.ReadLine());
         int original=a;

         string str="";

        while (a > 0)
        {
            str=str+(a%10);
            a=a/10;
        }

        int reverse=Convert.ToInt32(str);

        if (reverse == original)
        {
            Console.WriteLine("it is a Palindrome");
        }
        else
        {
            Console.WriteLine("not a Palindrome");

        }

    }
}