using System;

class LeapYear
{
    static void Main()
    {
        Console.WriteLine("Enter a year:");
        int year=Convert.ToInt32(Console.ReadLine());

        String ans=(year%4==0 && year%100!=0 || year%400==0)? "Leap Year" : "Not a Leap Year"; // here we are checking if the year is a leap year or not using ternary operator
        Console.WriteLine(ans);
    }
}