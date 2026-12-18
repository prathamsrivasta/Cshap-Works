using System;

class Minelement
{
    static void Main()
    {
        int[] arr = {20,40,10,30,50};

         int min=arr[0]; // Initialize min with the first element of the array

         for(int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < min)
            {
                min=arr[i]; // Update min if a smaller element is found
            }
        }

        Console.WriteLine("Minimum element in the array is: " + min);


    }
}