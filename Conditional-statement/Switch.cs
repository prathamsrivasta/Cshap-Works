using System;

class Switch
{
    static void Main()
    {
        Console.WriteLine("enter a character");
        char ch=Convert.ToChar(Console.ReadLine());

        switch (ch)
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
                Console.WriteLine("The character is a vowel");
                break;
            default:
                Console.WriteLine("The character is a consonant");
                break;


        }
    }
}