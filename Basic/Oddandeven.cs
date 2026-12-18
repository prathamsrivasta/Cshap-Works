using System;

class OddAndEven
{
    static void Main()
    {
        int num=15;

        string ans=(num%2==0)? "Even" : "Odd"; // here we are checking if the number is odd or even using ternary operator
        Console.WriteLine(ans);
    }
}