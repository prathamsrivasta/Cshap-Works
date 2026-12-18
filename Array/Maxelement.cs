using System;

class Maxelement
{
    static void Main()
    {
        int[] arr = {20,40,10,30,50};

         int max=arr[0]; // Initialize max with the first element of the array

         for(int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                max=arr[i]; // Update max if a larger element is found
            }
        }

        Console.WriteLine("Maximum element in the array is: " + max);


    }
}