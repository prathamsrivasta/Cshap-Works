using System;

class Countvowel{
        static void Main()
    {
        string str1="Hello";

        int[] freq= new int[256];// creating a fre array

        for(int i = 0; i < str1.Length; i++)
        {
            freq[str1[i]]++; // storing freq of string
        }

        for(int i=0; i < 256; i++)
        {
            if (freq[i] > 0)
            {
                Console.WriteLine((char)i+ " = "+ freq[i]);

            }
        }

    }

}