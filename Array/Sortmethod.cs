using System;

class Sortmethod
{
    static void Main()
    {
        int[] arr = {20,40,10,30,50};

        //sort()
        
        arr.Sort(arr); // Sort the array in ascending order

        for(int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine(arr[i]);
        }


    }
}