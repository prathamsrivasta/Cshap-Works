using System;

class CopyMethod
{
    static void Main()
    {
        int[] arr1= { 10, 20, 30, 40, 50 };
        int[] arr2 = new int[arr1.Length];

        Array.Copy(arr1, arr2, arr1.Length); // Copying elements from arr1 to arr2 and pass the length of the array
        
        foreach(int num in arr2)
        {
            Console.Write(num + " ");
        }
    }
}