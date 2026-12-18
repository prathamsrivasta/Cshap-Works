using System;

class Reversemethod
{
    static void Main()
    {
        int[] arr = { 10, 20, 30, 40, 50 };

        Array.Reverse(arr);

        foreach (int num in arr) // using foreach loop to print the reversed array
        {
            Console.Write(num + " ");
        }


    }
}