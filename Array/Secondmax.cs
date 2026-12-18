using System;

class Largest
{
    static void Main()
    {
        int max = int.MinValue;
        int secmax = int.MinValue;

        int[] arr = { 30, 25, 60, 45, 15 };

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                secmax = max;
                max = arr[i];
            }
            else if (arr[i] > secmax && arr[i] != max)
            {
                secmax = arr[i];
            }
        }

        Console.WriteLine("Largest: " + max);
        Console.WriteLine("Second Largest: " + secmax);
    }
}