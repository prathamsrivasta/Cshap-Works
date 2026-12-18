using System;

class Indexmethod
{
    static void Main()
    {
        int[] arr = {20,30,40,10,30,50};


    // IndexOf() method is used to find the index of a specific element in an array
    //    int index = Array.IndexOf(arr, 10); // Find the index of the element 30 in the array
    //     Console.WriteLine("Index of 30 is: " + index);

    //LastIndexOf() method is used to find the last index of a specific element in an array
        int lastIndex = Array.LastIndexOf(arr, 30); // Find the last index of the element 30 in the array
        Console.WriteLine( lastIndex);
    }
}