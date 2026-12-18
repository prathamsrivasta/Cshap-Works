using System;

class Simple
{
    static void Main()
    {
        // int[] arr = {1, 2, 3, 4, 5};

        // for(int i = 0; i < arr.Length; i++)
        // {
        //     Console.WriteLine(arr[i]);
        // }

        Console.WriteLine("Enter the size of the array:");
        int n= Convert.ToInt32(Console.ReadLine()); // size of the array

        int[] arr=new int[n];
         Console.WriteLine("Enter Array elements :");

        for(int i = 0; i < n; i++)
        {
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Array elements are :");


        for(int i = 0; i < n; i++)
        {
            Console.WriteLine(arr[i]);
        }
    }
}