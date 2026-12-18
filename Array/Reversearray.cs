using System;

class Reversearray
{
    static void Main()
    {
 

        int[] arr = {10,20,30,40,50};

        for (int i = arr.Length-1;i>=0;i--) // first using reverse loop
        {
            Console.WriteLine(arr[i]);
        }

        
       
    }
}