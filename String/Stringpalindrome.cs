using System;

class Stringpalindrome
{
    static void Main()
    {
 

        string str="Maam";
        string reverse="";

        str=str.ToLower();

        for (int i = str.Length-1;i>=0;i--)
        {
            reverse+=str[i];
        }

        if (str==reverse)
        {
            Console.WriteLine("it is a Palindrome");
        }
        else
        {
            Console.WriteLine("Not a Palindrome");
        }

       
    }
}