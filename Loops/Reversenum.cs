using System;

class Reversenum
{
    static void Main()
    {
        Console.WriteLine("Enter a number:");
        int num=Convert.ToInt32(Console.ReadLine()); 
        string str="";

        while (num > 0)
        {
            str=str+(num%10); // to get the last digit of the number
            // we used string concatenation to add the last digit to the string
            num=num/10; // to remove the last digit of the number 
        }
        Console.WriteLine(str);
    }
}