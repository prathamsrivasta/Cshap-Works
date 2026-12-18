using System;

class Reversearray
{
    static void Main()
    {
 

        int[] arr = {10,20,30,40,10,50};

        for (int i=0;i<arr.Length;i++)
        {
           for(int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                {
                    Console.WriteLine("Duplicate found :-" + arr[i]);
                    return;
                }
            }
        }
        Console.WriteLine("Duplicate not found");

       
    }
}