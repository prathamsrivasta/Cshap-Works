using System;

class Resizemethod
{
    static void Main()
    {
        int[] arr = {20,40,10};

        Console.WriteLine("Enter the number");
        int num=Convert.ToInt32(Console.ReadLine());

       // Resize() method is used to change the size of an array
        Array.Resize(ref arr, 5); // Resize the array to a new size of 5

        arr[3] = num; // Add the new element to the resized array
        arr[4]=50;

        foreach (int i in arr) // using foreach loop to print the resized array
        {
            Console.WriteLine(i);
        }



    }
}