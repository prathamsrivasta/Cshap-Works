using System;

class Countvowel{
        static void Main()
    {
        string str1="Hello World";

        int count=0;

        foreach(char ch in str1.ToLower())
        {
            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            {
                count++;
            }
        }

        Console.WriteLine(" Total number of vowel are "+ count);
    }

}

